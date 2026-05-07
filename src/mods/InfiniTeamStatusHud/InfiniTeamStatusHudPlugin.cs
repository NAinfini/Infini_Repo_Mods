using BepInEx;
using BepInEx.Configuration;
using InfiniCore;

namespace InfiniTeamStatusHud;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniTeamStatusHudPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.teamstatushud";
    public const string PluginName = "InfiniTeamStatusHud";
    public const string PluginVersion = "0.1.0";

    private void Awake()
    {
        Config.Bind("InfiniTeamStatusHud", "Enabled", false, "Reserved until HUD data providers and UI placement are verified.");
        InfiniCorePlugin.SharedLogger.Warning(
            PluginName,
            "HUD rendering is intentionally disabled until exact value/cart/player-state data providers and a non-overlapping UI surface are verified.");
    }
}
