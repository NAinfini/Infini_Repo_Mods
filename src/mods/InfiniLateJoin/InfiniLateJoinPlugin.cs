using BepInEx;
using BepInEx.Configuration;
using InfiniCore;

namespace InfiniLateJoin;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniLateJoinPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.latejoin";
    public const string PluginName = "InfiniLateJoin";
    public const string PluginVersion = "0.1.0";

    private void Awake()
    {
        Config.Bind("InfiniLateJoin", "Enabled", false, "Reserved until R.E.P.O. late-join spawn/state sync is verified.");
        InfiniCorePlugin.SharedLogger.Warning(
            PluginName,
            "Late join runtime patching is intentionally disabled until host-authoritative level, spawn, inventory, and upgrade sync paths are verified.");
    }
}
