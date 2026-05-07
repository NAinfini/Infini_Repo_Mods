using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using System.Reflection;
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
    private static ConfigEntry<KeyboardShortcut>? _nextTargetKey;
    private static ConfigEntry<KeyboardShortcut>? _previousTargetKey;
    private static ConfigEntry<float>? _normalMinDistance;
    private static ConfigEntry<float>? _normalMaxDistance;
    private static ConfigEntry<float>? _deathNearClipPlane;
    private static readonly AccessTools.FieldRef<SpectateCamera, float> NormalMinDistanceRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("normalMinDistance");

    private static readonly AccessTools.FieldRef<SpectateCamera, float> NormalMaxDistanceRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("normalMaxDistance");

    private static readonly AccessTools.FieldRef<SpectateCamera, float> DeathCameraNearClipPlaneRef =
        AccessTools.FieldRefAccess<SpectateCamera, float>("deathCameraNearClipPlane");

    private static readonly MethodInfo? PlayerSwitchMethod =
        AccessTools.Method(typeof(SpectateCamera), "PlayerSwitch");

    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSpectatorTools", "Enabled", true, "Enable verified spectator UI helpers.");
        _showDeadMarker = Config.Bind("InfiniSpectatorTools", "ShowDeadMarker", true, "Append a compact marker to the existing spectator name UI.");
        _nextTargetKey = Config.Bind("InfiniSpectatorTools", "NextTargetKey", new KeyboardShortcut(KeyCode.E), "Switch to the next spectator target through the game's verified PlayerSwitch path.");
        _previousTargetKey = Config.Bind("InfiniSpectatorTools", "PreviousTargetKey", new KeyboardShortcut(KeyCode.Q), "Switch to the previous spectator target through the game's verified PlayerSwitch path.");
        _normalMinDistance = Config.Bind("InfiniSpectatorTools", "NormalMinDistance", 1.5f, new ConfigDescription("Spectator camera minimum orbit distance.", new AcceptableValueRange<float>(0.1f, 20f)));
        _normalMaxDistance = Config.Bind("InfiniSpectatorTools", "NormalMaxDistance", 8f, new ConfigDescription("Spectator camera maximum orbit distance.", new AcceptableValueRange<float>(0.1f, 30f)));
        _deathNearClipPlane = Config.Bind("InfiniSpectatorTools", "DeathNearClipPlane", 0.03f, new ConfigDescription("Spectator death camera near clip plane.", new AcceptableValueRange<float>(0.01f, 1f)));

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

    internal static void HandleTargetInput(SpectateCamera camera)
    {
        if (_enabled?.Value != true || camera is null)
        {
            return;
        }

        if (_nextTargetKey?.Value.IsDown() == true)
        {
            SwitchPlayer(camera, next: true);
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Switched spectator target forward.");
        }

        if (_previousTargetKey?.Value.IsDown() == true)
        {
            SwitchPlayer(camera, next: false);
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Switched spectator target backward.");
        }
    }

    private static void SwitchPlayer(SpectateCamera camera, bool next)
    {
        if (PlayerSwitchMethod is null)
        {
            InfiniCorePlugin.SharedLogger.Error(PluginName, "Cannot switch spectator target; SpectateCamera.PlayerSwitch was not found.");
            return;
        }

        PlayerSwitchMethod.Invoke(camera, new object[] { next });
    }
}
