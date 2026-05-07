using BepInEx;
using HarmonyLib;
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
        RegisterDisabled(SuiteModuleId.EndScreenSummary, "End Screen Summary", "Waiting for verified R.E.P.O. 0.4 hooks.");
        RegisterDisabled(SuiteModuleId.ShrinkCart, "Shrink Cart", "Waiting for verified C.A.R.T and valuable hooks.");
        RegisterDisabled(SuiteModuleId.HealthRegen, "Health Regen", "Waiting for verified player health hooks.");
        RegisterDisabled(SuiteModuleId.StaminaRegen, "Stamina Regen", "Waiting for verified stamina hooks.");
        RegisterDisabled(SuiteModuleId.SharedHealthPacks, "Shared Health Packs", "Waiting for verified health pack hooks.");
        RegisterDisabled(SuiteModuleId.ReviveHead, "Revive Head", "Waiting for verified revive/head hooks.");
        RegisterDisabled(SuiteModuleId.MorePlayers, "More Players", "Waiting for verified lobby hooks.");
        RegisterDisabled(SuiteModuleId.LateJoin, "Late Join", "Waiting for verified join and state sync hooks.");
        RegisterDisabled(SuiteModuleId.SharedTeamUpgrades, "Shared Team Upgrades", "Waiting for verified upgrade hooks.");
        RegisterDisabled(SuiteModuleId.PingSystem, "Ping System", "Waiting for verified input/network/UI hooks.");
        RegisterDisabled(SuiteModuleId.SafeZoneProtection, "Safe Zone Protection", "Waiting for verified zone and damage hooks.");
        RegisterDisabled(SuiteModuleId.TeamStatusHud, "Team Status HUD", "Waiting for verified UI hooks.");
        RegisterDisabled(SuiteModuleId.SpectatorTools, "Spectator Tools", "Waiting for verified spectator hooks.");
        RegisterDisabled(SuiteModuleId.PerformanceGuard, "Performance Guard", "Waiting for diagnostics integration.");
        RegisterDisabled(SuiteModuleId.ExtractionControl, "Extraction Control", "Waiting for verified extraction hooks.");
        RegisterDisabled(SuiteModuleId.ShopImprovements, "Shop Improvements", "Waiting for verified shop hooks.");
        RegisterDisabled(SuiteModuleId.InventoryCarryQol, "Inventory / Carry QoL", "Waiting for verified inventory hooks.");
        RegisterDisabled(SuiteModuleId.FlashlightQol, "Flashlight QoL", "Waiting for verified flashlight hooks.");
        RegisterDisabled(SuiteModuleId.DeathChat, "Death Chat", "Waiting for verified chat and ping hooks.");
    }

    private void RegisterDisabled(SuiteModuleId id, string displayName, string reason)
    {
        var descriptor = ModuleDescriptor.Create(id, displayName, reason);
        _moduleRegistry.Register(SuiteModuleRegistration.Disabled(descriptor, reason));
    }
}
