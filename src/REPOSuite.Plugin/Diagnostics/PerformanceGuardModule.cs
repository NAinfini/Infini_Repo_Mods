using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using Photon.Pun;
using REPOSuite.Core.Diagnostics;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace REPOSuite.Plugin.Diagnostics;

internal sealed class PerformanceGuardModule
{
    private const string ModuleName = "PerformanceGuard";
    private const string HostPluginManifestProperty = "REPOSuiteHostPlugins";

    private readonly SuiteLogger _logger;
    private readonly SuiteModuleRegistry _moduleRegistry;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<KeyCode> _copyDebugReportKey;
    private readonly ConfigEntry<float> _joinWatchdogSeconds;
    private readonly JoinWatchdog _joinWatchdog;
    private bool _loggedCopyKey;
    private bool _reportedJoinStuck;

    public PerformanceGuardModule(ConfigFile config, SuiteLogger logger, SuiteModuleRegistry moduleRegistry)
    {
        _logger = logger;
        _moduleRegistry = moduleRegistry;
        _enabled = config.Bind("Performance Guard", "Enabled", true, "Enable startup diagnostics and copyable debug reports.");
        _copyDebugReportKey = config.Bind("Performance Guard", "CopyDebugReportKey", KeyCode.F8, "Key used to copy a REPO Suite debug report to the clipboard.");
        _joinWatchdogSeconds = config.Bind("Performance Guard", "JoinWatchdogSeconds", 30f, "Seconds to wait before reporting a stuck lobby join.");
        _joinWatchdog = new JoinWatchdog(_joinWatchdogSeconds.Value);
    }

    public static PerformanceGuardModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger, SuiteModuleRegistry moduleRegistry)
    {
        Instance = new PerformanceGuardModule(config, logger, moduleRegistry);
        logger.Info(ModuleName, "Performance Guard module initialized.");
    }

    public void Tick()
    {
        if (!_enabled.Value)
        {
            return;
        }

        if (!_loggedCopyKey)
        {
            _logger.Info(ModuleName, $"Press {_copyDebugReportKey.Value} to copy the debug report.");
            _loggedCopyKey = true;
        }

        if (!Input.GetKeyDown(_copyDebugReportKey.Value))
        {
            CheckJoinWatchdog();
            return;
        }

        GUIUtility.systemCopyBuffer = BuildDebugReport();
        _logger.Info(ModuleName, "Copied debug report to clipboard.");
        CheckJoinWatchdog();
    }

    public void MarkJoinStarted()
    {
        if (!_enabled.Value)
        {
            return;
        }

        _joinWatchdog.Start(Time.time);
        _reportedJoinStuck = false;
        _logger.Info(ModuleName, "Lobby join started. Compatibility watchdog armed.");
    }

    public void MarkJoinCompleted()
    {
        _joinWatchdog.Stop();
        _reportedJoinStuck = false;

        if (!_enabled.Value)
        {
            return;
        }

        PublishHostPluginManifest();
        CompareHostPluginManifest();
    }

    public void ReportJoinFailed(short returnCode, string cause)
    {
        _joinWatchdog.Stop();
        _reportedJoinStuck = false;

        if (!_enabled.Value)
        {
            return;
        }

        var message = $"Lobby join failed ({returnCode}): {NormalizeCause(cause)}";
        _logger.Error(ModuleName, message);
        ShowErrorPopup("REPO Suite Lobby Join Failed", $"{message}\n\nPress {_copyDebugReportKey.Value} to copy diagnostics.");
    }

    public void ReportDisconnected(string cause)
    {
        _joinWatchdog.Stop();
        _reportedJoinStuck = false;

        if (!_enabled.Value)
        {
            return;
        }

        var message = $"Disconnected while joining or in lobby: {NormalizeCause(cause)}";
        _logger.Warning(ModuleName, message);
    }

    private string BuildDebugReport()
    {
        var builder = new DebugReportBuilder()
            .WithSuiteVersion(SuitePlugin.PluginVersion)
            .WithGameVersion(Application.version)
            .WithBepInExVersion(typeof(BaseUnityPlugin).Assembly.GetName().Version.ToString())
            .WithLogger(_logger);

        foreach (var plugin in GetInstalledPlugins())
        {
            builder.WithInstalledPlugin($"{plugin.Name} ({plugin.Guid}) {plugin.Version}");
        }

        foreach (var module in _moduleRegistry.GetEnabledModules())
        {
            builder.WithEnabledModule(module.Descriptor.DisplayName);
        }

        foreach (var module in _moduleRegistry.GetDisabledModules())
        {
            builder.WithDisabledModule(module.Descriptor.DisplayName, module.DisableReason ?? "No reason provided.");
        }

        return builder.Build();
    }

    private void CheckJoinWatchdog()
    {
        if (_reportedJoinStuck || !_joinWatchdog.IsStuck(Time.time))
        {
            return;
        }

        _reportedJoinStuck = true;
        var message = $"Lobby join appears stuck after {_joinWatchdogSeconds.Value:0.#} seconds. Possible mod mismatch, Photon state issue, or host not responding.";
        _logger.Error(ModuleName, message);
        ShowErrorPopup("REPO Suite Lobby Join Stuck", $"{message}\n\nPress {_copyDebugReportKey.Value} to copy diagnostics.");
    }

    private void PublishHostPluginManifest()
    {
        if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        var manifest = InstalledPluginManifestSerializer.Serialize(GetInstalledPlugins());
        var properties = new Hashtable
        {
            { HostPluginManifestProperty, manifest }
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(properties, null, null);
        _logger.Info(ModuleName, "Published host plugin manifest to room properties.");
    }

    private void CompareHostPluginManifest()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null ||
            !PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(HostPluginManifestProperty, out var manifestValue) ||
            manifestValue is not string manifest ||
            string.IsNullOrWhiteSpace(manifest))
        {
            _logger.Warning(ModuleName, "Host plugin manifest was not available in room properties.");
            return;
        }

        var report = PluginCompatibilityReport.Compare(
            GetInstalledPlugins(),
            InstalledPluginManifestSerializer.Deserialize(manifest));

        if (report.IsCompatible)
        {
            _logger.Info(ModuleName, "Local plugins match host plugin manifest.");
            return;
        }

        foreach (var issue in report.Issues)
        {
            _logger.Error(ModuleName, issue);
        }

        ShowErrorPopup("REPO Suite Mod Mismatch", string.Join("\n", report.Issues));
    }

    private static IReadOnlyList<InstalledPluginInfo> GetInstalledPlugins()
    {
        return Chainloader.PluginInfos.Values
            .Select(plugin => new InstalledPluginInfo(
                plugin.Metadata.GUID,
                plugin.Metadata.Name,
                plugin.Metadata.Version.ToString()))
            .OrderBy(plugin => plugin.Guid, StringComparer.Ordinal)
            .ToArray();
    }

    private static string NormalizeCause(string cause)
    {
        return string.IsNullOrWhiteSpace(cause) ? "unknown" : cause.Trim();
    }

    private static void ShowErrorPopup(string title, string body)
    {
        if (MenuManager.instance is null)
        {
            return;
        }

        MenuManager.instance.PagePopUpScheduled(
            title,
            Color.red,
            $"<b>Cause:\n</b>{body}",
            "Ok Dang",
            true);
    }
}
