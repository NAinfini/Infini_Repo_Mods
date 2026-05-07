using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Revive;

namespace InfiniReviveHead;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniReviveHeadPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.revivehead";
    public const string PluginName = "InfiniReviveHead";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<PlayerDeathHead, bool> InTruckRef =
        AccessTools.FieldRefAccess<PlayerDeathHead, bool>("inTruck");

    private static readonly AccessTools.FieldRef<PlayerDeathHead, bool> InExtractionPointRef =
        AccessTools.FieldRefAccess<PlayerDeathHead, bool>("inExtractionPoint");

    private static readonly ConditionalWeakTable<PlayerDeathHead, ReviveHeadState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _reviveInTruck;
    private static ConfigEntry<bool>? _reviveInExtraction;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniReviveHead", "Enabled", true, "Enable reviving dead players when their head reaches a configured zone.");
        _reviveInTruck = Config.Bind("InfiniReviveHead", "ReviveInTruck", true, "Revive when the head reaches the truck.");
        _reviveInExtraction = Config.Bind("InfiniReviveHead", "ReviveInExtraction", true, "Revive when the head reaches the extraction zone.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniReviveHeadPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Tick(PlayerDeathHead deathHead)
    {
        if (deathHead is null || _enabled is null || _reviveInTruck is null || _reviveInExtraction is null)
        {
            return;
        }

        var state = States.GetOrCreateValue(deathHead);
        var policy = new ReviveHeadPolicy(_enabled.Value, _reviveInTruck.Value, _reviveInExtraction.Value);
        if (!policy.ShouldRevive(InTruckRef(deathHead), InExtractionPointRef(deathHead), state.HasRevived))
        {
            return;
        }

        deathHead.Revive();
        state.HasRevived = true;
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Revived player from death head zone trigger.");
    }

    private sealed class ReviveHeadState
    {
        public bool HasRevived { get; set; }
    }
}
