using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using TMPro;
using UnityEngine;

namespace InfiniSafeZoneProtection;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSafeZoneProtectionPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.safezoneprotection";
    public const string PluginName = "InfiniSafeZoneProtection";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar>? PlayerAvatarRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<PlayerAvatar, bool>? IsLocalRef =
        SafeAccessTools.SafeFieldRef<PlayerAvatar, bool>("isLocal");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InTruckRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inTruck");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InExtractionPointRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inExtractionPoint");

    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>? ImpactPhysGrabObjectRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>("physGrabObject");

    private static readonly Color IndicatorPanelColor  = new Color(0.035f, 0.043f, 0.048f, 0.82f);
    private static readonly Color IndicatorAccentColor = new Color(0.4f,   0.95f,  0.7f,   0.95f);

    private static InfiniHud.HudPanel? _indicatorPanel;
    private static TextMeshProUGUI?    _indicatorLabel;

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _protectTruck;
    private static ConfigEntry<bool>? _protectExtraction;
    private static ConfigEntry<bool>? _protectValuables;
    private static ConfigEntry<bool>? _showProtectionIndicator;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("InfiniSafeZoneProtection", "Enabled", true, "Prevent player damage while inside safe zones.");
        _protectTruck = Config.Bind("InfiniSafeZoneProtection", "ProtectTruck", true, "Prevent player damage while inside the truck.");
        _protectExtraction = Config.Bind("InfiniSafeZoneProtection", "ProtectExtraction", true, "Prevent player damage while inside the extraction zone.");
        _protectValuables = Config.Bind("InfiniSafeZoneProtection", "ProtectValuables", true, "Prevent valuable break/value loss while inside configured safe zones.");
        _showProtectionIndicator = Config.Bind("InfiniSafeZoneProtection", "ShowProtectionIndicator", true, "Show a HUD indicator when the local player is inside a safe zone.");

        Log.Config("Enabled", _enabled.Value);
        Log.Config("ProtectTruck", _protectTruck.Value);
        Log.Config("ProtectExtraction", _protectExtraction.Value);
        Log.Config("ProtectValuables", _protectValuables.Value);
        Log.Config("ShowProtectionIndicator", _showProtectionIndicator.Value);

        if (PlayerAvatarRef == null || IsLocalRef == null || InTruckRef == null || InExtractionPointRef == null)
        {
            Log.Error("Critical field references failed — mod will not function");
            return;
        }

        new Harmony(PluginGuid).PatchAll(typeof(InfiniSafeZoneProtectionPlugin).Assembly);
        InfiniRuntimeHost.RegisterUpdate(UpdateIndicator);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static bool ShouldAllowPlayerDamage(PlayerHealth playerHealth)
    {
        if (playerHealth is null || _enabled?.Value != true) return true;
        if (PlayerAvatarRef is null || IsLocalRef is null || InTruckRef is null || InExtractionPointRef is null) return true;

        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar is null) return true;

        if (PhotonNetwork.InRoom && !IsLocalRef(avatar)) return true;

        var rvc = avatar.RoomVolumeCheck;
        if (rvc is null) return true;

        var inTruck = InTruckRef(rvc);
        var inExtraction = InExtractionPointRef(rvc);

        if (ShouldBlock(inTruck, inExtraction, _protectTruck!.Value, _protectExtraction!.Value))
        {
            Log.Debug($"Blocked player damage in safe zone (truck={inTruck}, extraction={inExtraction})");
            return false;
        }

        return true;
    }

    internal static bool ShouldAllowValuableDamage(PhysGrabObjectImpactDetector impactDetector)
    {
        if (impactDetector is null || _enabled?.Value != true || _protectValuables?.Value != true) return true;
        if (ImpactPhysGrabObjectRef is null || InTruckRef is null || InExtractionPointRef is null) return true;
        if (!impactDetector.isValuable) return true;

        var physGrabObject = ImpactPhysGrabObjectRef(impactDetector);
        var rvc = ResolveRoomVolumeCheck(physGrabObject);
        if (rvc is null) return true;

        var inTruck = InTruckRef(rvc);
        var inExtraction = InExtractionPointRef(rvc);

        if (ShouldBlock(inTruck, inExtraction, _protectTruck!.Value, _protectExtraction!.Value))
        {
            Log.Debug($"Blocked valuable damage in safe zone (truck={inTruck}, extraction={inExtraction})");
            return false;
        }

        return true;
    }

    private static bool ShouldBlock(bool inTruck, bool inExtraction, bool protectTruck, bool protectExtraction)
    {
        return (inTruck && protectTruck) || (inExtraction && protectExtraction);
    }

    private static RoomVolumeCheck? ResolveRoomVolumeCheck(PhysGrabObject? physGrabObject)
    {
        if (physGrabObject is null) return null;
        return physGrabObject.GetComponent<RoomVolumeCheck>()
            ?? physGrabObject.GetComponentInChildren<RoomVolumeCheck>()
            ?? physGrabObject.GetComponentInParent<RoomVolumeCheck>();
    }

    // -------------------------------------------------------------------------
    // Protection indicator HUD
    // -------------------------------------------------------------------------

    private static void EnsureIndicatorPanel()
    {
        if (_indicatorPanel != null && _indicatorPanel.Root != null) return;
        _indicatorPanel = null;
        _indicatorLabel = null;

        _indicatorPanel = InfiniHud.CreatePanel("SafeZoneIndicator", HudAnchor.BottomCenter, new Vector2(220f, 40f), new Vector2(0f, 90f));
        if (_indicatorPanel == null) return;

        InfiniHud.CreateImage(_indicatorPanel, "BG",     IndicatorPanelColor,  new Vector2(220f, 40f), Vector2.zero);
        InfiniHud.CreateImage(_indicatorPanel, "Accent", IndicatorAccentColor, new Vector2(220f, 3f),  new Vector2(0f, 18.5f));
        _indicatorLabel = InfiniHud.CreateText(_indicatorPanel, "Label", "PROTECTED", 16, IndicatorAccentColor,
            TextAlignmentOptions.Center, new Vector2(220f, 34f), Vector2.zero);

        _indicatorPanel.SetVisible(false);
        Log.Debug("SafeZoneIndicator panel created");
    }

    private static void UpdateIndicator()
    {
        try
        {
            if (_enabled?.Value != true || _showProtectionIndicator?.Value != true
                || (!GameState.IsInLevel() && !GameState.IsInShop()))
            {
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(false);
                return;
            }

            if (InTruckRef == null || InExtractionPointRef == null)
            {
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(false);
                return;
            }

            var avatar = PlayerController.instance?.playerAvatarScript;
            if (avatar == null)
            {
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(false);
                return;
            }

            var rvc = avatar.RoomVolumeCheck;
            if (rvc == null)
            {
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(false);
                return;
            }

            var inSafeZone = (InTruckRef(rvc) && _protectTruck?.Value == true)
                          || (InExtractionPointRef(rvc) && _protectExtraction?.Value == true);

            if (inSafeZone)
            {
                EnsureIndicatorPanel();
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(true);
            }
            else
            {
                if (_indicatorPanel != null && _indicatorPanel.Root != null)
                    _indicatorPanel.SetVisible(false);
            }
        }
        catch (Exception ex)
        {
            Log.Error("UpdateIndicator failed", ex);
        }
    }
}
