using BepInEx;
using BepInEx.Configuration;
using REPOSuite.Core.Diagnostics;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Modules;
using UnityEngine;

namespace REPOSuite.Plugin.Diagnostics;

internal sealed class PerformanceGuardModule
{
    private const string ModuleName = "PerformanceGuard";

    private readonly SuiteLogger _logger;
    private readonly SuiteModuleRegistry _moduleRegistry;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<KeyCode> _copyDebugReportKey;
    private bool _loggedCopyKey;

    public PerformanceGuardModule(ConfigFile config, SuiteLogger logger, SuiteModuleRegistry moduleRegistry)
    {
        _logger = logger;
        _moduleRegistry = moduleRegistry;
        _enabled = config.Bind("Performance Guard", "Enabled", true, "Enable startup diagnostics and copyable debug reports.");
        _copyDebugReportKey = config.Bind("Performance Guard", "CopyDebugReportKey", KeyCode.F8, "Key used to copy a REPO Suite debug report to the clipboard.");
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
            return;
        }

        GUIUtility.systemCopyBuffer = BuildDebugReport();
        _logger.Info(ModuleName, "Copied debug report to clipboard.");
    }

    private string BuildDebugReport()
    {
        var builder = new DebugReportBuilder()
            .WithSuiteVersion(SuitePlugin.PluginVersion)
            .WithGameVersion(Application.version)
            .WithBepInExVersion(typeof(BaseUnityPlugin).Assembly.GetName().Version.ToString())
            .WithLogger(_logger);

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
}
