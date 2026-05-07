using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using REPOSuite.Core.Diagnostics;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Modules;
using UnityEngine;

namespace InfiniPerformanceGuard;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniPerformanceGuardPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.performanceguard";
    public const string PluginName = "InfiniPerformanceGuard";
    public const string PluginVersion = "0.1.0";
    private const string HostPluginManifestProperty = "InfiniHostPlugins";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<KeyCode>? _copyDebugReportKey;
    private static ConfigEntry<float>? _joinWatchdogSeconds;
    private static JoinWatchdog? _joinWatchdog;
    private static bool _loggedCopyKey;
    private static bool _reportedJoinStuck;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniPerformanceGuard", "Enabled", true, "Enable startup diagnostics and copyable debug reports.");
        _copyDebugReportKey = Config.Bind("InfiniPerformanceGuard", "CopyDebugReportKey", KeyCode.F8, "Key used to copy an Infini debug report to the clipboard.");
        _joinWatchdogSeconds = Config.Bind("InfiniPerformanceGuard", "JoinWatchdogSeconds", 30f, new ConfigDescription("Seconds to wait before reporting a stuck lobby join.", new AcceptableValueRange<float>(5f, 120f)));
        _joinWatchdog = new JoinWatchdog(_joinWatchdogSeconds.Value);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniPerformanceGuardPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void Update()
    {
        Tick();
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Tick()
    {
        if (_enabled?.Value != true || _copyDebugReportKey is null)
        {
            return;
        }

        if (!_loggedCopyKey)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Press {_copyDebugReportKey.Value} to copy the debug report.");
            _loggedCopyKey = true;
        }

        if (!Input.GetKeyDown(_copyDebugReportKey.Value))
        {
            CheckJoinWatchdog();
            return;
        }

        GUIUtility.systemCopyBuffer = BuildDebugReport();
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Copied debug report to clipboard.");
        CheckJoinWatchdog();
    }

    internal static void MarkJoinStarted()
    {
        if (_enabled?.Value != true || _joinWatchdog is null)
        {
            return;
        }

        _joinWatchdog.Start(Time.time);
        _reportedJoinStuck = false;
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Lobby join started. Compatibility watchdog armed.");
    }

    internal static void MarkJoinCompleted()
    {
        _joinWatchdog?.Stop();
        _reportedJoinStuck = false;

        if (_enabled?.Value != true)
        {
            return;
        }

        PublishHostPluginManifest();
        CompareHostPluginManifest();
    }

    internal static void ReportJoinFailed(short returnCode, string cause)
    {
        _joinWatchdog?.Stop();
        _reportedJoinStuck = false;

        if (_enabled?.Value != true || _copyDebugReportKey is null)
        {
            return;
        }

        var message = $"Lobby join failed ({returnCode}): {NormalizeCause(cause)}";
        InfiniCorePlugin.SharedLogger.Error(PluginName, message);
        ShowErrorPopup("Infini Lobby Join Failed", $"{message}\n\nPress {_copyDebugReportKey.Value} to copy diagnostics.");
    }

    internal static void ReportDisconnected(string cause)
    {
        _joinWatchdog?.Stop();
        _reportedJoinStuck = false;

        if (_enabled?.Value != true)
        {
            return;
        }

        var message = $"Disconnected while joining or in lobby: {NormalizeCause(cause)}";
        InfiniCorePlugin.SharedLogger.Warning(PluginName, message);
    }

    private static string BuildDebugReport()
    {
        var registry = new SuiteModuleRegistry();
        registry.Register(SuiteModuleRegistration.Enabled(SuiteModuleCatalog.Find(SuiteModuleId.PerformanceGuard)));

        var builder = new DebugReportBuilder()
            .WithSuiteVersion(PluginVersion)
            .WithGameVersion(Application.version)
            .WithBepInExVersion(typeof(BaseUnityPlugin).Assembly.GetName().Version.ToString())
            .WithLogger(InfiniCorePlugin.SharedLogger);

        foreach (var plugin in GetInstalledPlugins())
        {
            builder.WithInstalledPlugin($"{plugin.Name} ({plugin.Guid}) {plugin.Version}");
        }

        foreach (var module in registry.GetEnabledModules())
        {
            builder.WithEnabledModule(module.Descriptor.DisplayName);
        }

        return builder.Build();
    }

    private static void CheckJoinWatchdog()
    {
        if (_joinWatchdog is null || _joinWatchdogSeconds is null || _copyDebugReportKey is null ||
            _reportedJoinStuck || !_joinWatchdog.IsStuck(Time.time))
        {
            return;
        }

        _reportedJoinStuck = true;
        var message = $"Lobby join appears stuck after {_joinWatchdogSeconds.Value:0.#} seconds. Possible mod mismatch, Photon state issue, or host not responding.";
        InfiniCorePlugin.SharedLogger.Error(PluginName, message);
        ShowErrorPopup("Infini Lobby Join Stuck", $"{message}\n\nPress {_copyDebugReportKey.Value} to copy diagnostics.");
    }

    private static void PublishHostPluginManifest()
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
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Published host plugin manifest to room properties.");
    }

    private static void CompareHostPluginManifest()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null ||
            !PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(HostPluginManifestProperty, out var manifestValue) ||
            manifestValue is not string manifest ||
            string.IsNullOrWhiteSpace(manifest))
        {
            InfiniCorePlugin.SharedLogger.Warning(PluginName, "Host plugin manifest was not available in room properties.");
            return;
        }

        var report = PluginCompatibilityReport.Compare(
            GetInstalledPlugins(),
            InstalledPluginManifestSerializer.Deserialize(manifest));

        if (report.IsCompatible)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Local plugins match host plugin manifest.");
            return;
        }

        foreach (var issue in report.Issues)
        {
            InfiniCorePlugin.SharedLogger.Error(PluginName, issue);
        }

        ShowErrorPopup("Infini Mod Mismatch", string.Join("\n", report.Issues));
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
