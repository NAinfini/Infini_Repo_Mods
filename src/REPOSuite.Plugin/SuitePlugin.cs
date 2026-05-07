using BepInEx;
using HarmonyLib;
using REPOSuite.Core.Configuration;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Modules;

namespace REPOSuite.Plugin;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class SuitePlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.repo.suite";
    public const string PluginName = "REPO Suite";
    public const string PluginVersion = "0.1.0";

    private readonly SuiteLogger _suiteLogger = new(SuiteLogLevel.Info, capacity: 200);
    private readonly SuiteModuleRegistry _moduleRegistry = new();
    private readonly SuiteConfigSnapshot _configSnapshot = SuiteConfigSnapshot.DefaultFor(SuiteModuleCatalog.All);
    private Harmony? _harmony;

    private void Awake()
    {
        _suiteLogger.Info("Core", $"{PluginName} {PluginVersion} starting.");
        RegisterInitialModules();

        _harmony = new Harmony(PluginGuid);
        _suiteLogger.Info("Core", "Gameplay patches are disabled until R.E.P.O. 0.4 hooks are verified.");

        Logger.LogInfo($"{PluginName} initialized with {_moduleRegistry.GetAllModules().Count} module descriptors.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
        _suiteLogger.Info("Core", $"{PluginName} unloaded.");
    }

    private void RegisterInitialModules()
    {
        foreach (var descriptor in SuiteModuleCatalog.All)
        {
            var moduleConfig = _configSnapshot.GetModule(descriptor.Id);
            var registration = moduleConfig.IsEnabled
                ? SuiteModuleRegistration.Enabled(descriptor)
                : SuiteModuleRegistration.Disabled(descriptor, "Waiting for verified R.E.P.O. 0.4 gameplay hooks.");

            _moduleRegistry.Register(registration);
        }
    }
}
