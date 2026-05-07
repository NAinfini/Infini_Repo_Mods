using BepInEx;
using HarmonyLib;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Modules;
using REPOSuite.Plugin.Diagnostics;
using REPOSuite.Plugin.Extraction;
using REPOSuite.Plugin.Flashlight;
using REPOSuite.Plugin.Health;
using REPOSuite.Plugin.Revive;
using REPOSuite.Plugin.SafeZones;
using REPOSuite.Plugin.Shop;
using REPOSuite.Plugin.Stamina;
using REPOSuite.Plugin.Upgrades;

namespace REPOSuite.Plugin;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class SuitePlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.repo.suite";
    public const string PluginName = "REPO Suite";
    public const string PluginVersion = "0.1.0";

    private readonly SuiteLogger _suiteLogger = new(SuiteLogLevel.Info, capacity: 200);
    private readonly SuiteModuleRegistry _moduleRegistry = new();
    private Harmony? _harmony;

    private void Awake()
    {
        _suiteLogger.Info("Core", $"{PluginName} {PluginVersion} starting.");
        PerformanceGuardModule.Initialize(Config, _suiteLogger, _moduleRegistry);
        ExtractionControlModule.Initialize(Config, _suiteLogger);
        FlashlightQolModule.Initialize(Config, _suiteLogger);
        HealthRegenModule.Initialize(Config, _suiteLogger);
        SafeZoneProtectionModule.Initialize(Config, _suiteLogger);
        ShopImprovementsModule.Initialize(Config, _suiteLogger);
        SharedHealthPacksModule.Initialize(Config, _suiteLogger);
        SharedTeamUpgradesModule.Initialize(Config, _suiteLogger);
        ReviveHeadModule.Initialize(Config, _suiteLogger);
        StaminaRegenModule.Initialize(Config, _suiteLogger);
        RegisterInitialModules();

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(SuitePlugin).Assembly);
        _suiteLogger.Info("Core", "Verified gameplay patches installed.");

        Logger.LogInfo($"{PluginName} initialized with {_moduleRegistry.GetAllModules().Count} module descriptors.");
    }

    private void Update()
    {
        PerformanceGuardModule.Instance?.Tick();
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
            var isEnabled = descriptor.Id switch
            {
                SuiteModuleId.HealthRegen => HealthRegenModule.Instance?.IsEnabled == true,
                SuiteModuleId.StaminaRegen => StaminaRegenModule.Instance?.IsEnabled == true,
                SuiteModuleId.SharedHealthPacks => SharedHealthPacksModule.Instance?.IsEnabled == true,
                SuiteModuleId.ReviveHead => ReviveHeadModule.Instance?.IsEnabled == true,
                SuiteModuleId.FlashlightQol => FlashlightQolModule.Instance?.IsEnabled == true,
                SuiteModuleId.ExtractionControl => ExtractionControlModule.Instance?.IsEnabled == true,
                SuiteModuleId.PerformanceGuard => PerformanceGuardModule.Instance?.IsEnabled == true,
                SuiteModuleId.SafeZoneProtection => SafeZoneProtectionModule.Instance?.IsEnabled == true,
                SuiteModuleId.ShopImprovements => ShopImprovementsModule.Instance?.IsEnabled == true,
                SuiteModuleId.SharedTeamUpgrades => SharedTeamUpgradesModule.Instance?.IsEnabled == true,
                _ => false
            };

            var disabledReason = descriptor.Id is SuiteModuleId.HealthRegen or SuiteModuleId.StaminaRegen
                ? "Disabled by config."
                : "Waiting for verified R.E.P.O. 0.4 gameplay hooks.";

            var registration = isEnabled
                ? SuiteModuleRegistration.Enabled(descriptor)
                : SuiteModuleRegistration.Disabled(descriptor, disabledReason);

            _moduleRegistry.Register(registration);
        }
    }
}
