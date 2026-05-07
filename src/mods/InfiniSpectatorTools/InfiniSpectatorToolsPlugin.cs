using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;

namespace InfiniSpectatorTools;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSpectatorToolsPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.spectatortools";
    public const string PluginName = "InfiniSpectatorTools";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _showDeadMarker;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSpectatorTools", "Enabled", true, "Enable verified spectator UI helpers.");
        _showDeadMarker = Config.Bind("InfiniSpectatorTools", "ShowDeadMarker", true, "Append a compact marker to the existing spectator name UI.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSpectatorToolsPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Camera state changes are not patched yet.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static string ResolveSpectatorName(string name)
    {
        if (_enabled?.Value != true || _showDeadMarker?.Value != true || string.IsNullOrWhiteSpace(name))
        {
            return name;
        }

        return name.Contains("[DEAD]") ? name : $"{name} [DEAD]";
    }
}
