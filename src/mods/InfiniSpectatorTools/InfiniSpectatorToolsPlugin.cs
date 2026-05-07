using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using UnityEngine;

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
    private static ConfigEntry<float>? _normalMinDistance;
    private static ConfigEntry<float>? _normalMaxDistance;
    private static ConfigEntry<float>? _deathNearClipPlane;
    private static readonly AccessTools.FieldRef<SpectateCamera, float> NormalMinDistanceRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("normalMinDistance");

    private static readonly AccessTools.FieldRef<SpectateCamera, float> NormalMaxDistanceRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("normalMaxDistance");

    private static readonly AccessTools.FieldRef<SpectateCamera, float> DeathCameraNearClipPlaneRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("deathCameraNearClipPlane");

    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSpectatorTools", "Enabled", true, "Enable verified spectator UI helpers.");
        _showDeadMarker = Config.Bind("InfiniSpectatorTools", "ShowDeadMarker", true, "Append a compact marker to the existing spectator name UI.");
        _normalMinDistance = Config.Bind("InfiniSpectatorTools", "NormalMinDistance", 1.5f, "Spectator camera minimum orbit distance.");
        _normalMaxDistance = Config.Bind("InfiniSpectatorTools", "NormalMaxDistance", 8f, "Spectator camera maximum orbit distance.");
        _deathNearClipPlane = Config.Bind("InfiniSpectatorTools", "DeathNearClipPlane", 0.03f, "Spectator death camera near clip plane.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSpectatorToolsPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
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

    internal static void ApplyCameraSettings(SpectateCamera camera)
    {
        if (_enabled?.Value != true || camera is null)
        {
            return;
        }

        NormalMinDistanceRef(camera) = Mathf.Max(0.1f, _normalMinDistance?.Value ?? NormalMinDistanceRef(camera));
        NormalMaxDistanceRef(camera) = Mathf.Max(NormalMinDistanceRef(camera), _normalMaxDistance?.Value ?? NormalMaxDistanceRef(camera));
        DeathCameraNearClipPlaneRef(camera) = Mathf.Max(0.01f, _deathNearClipPlane?.Value ?? DeathCameraNearClipPlaneRef(camera));
    }
}
