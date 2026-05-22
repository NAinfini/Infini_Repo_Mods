using System;
using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InfiniSafeZoneProtection;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSafeZoneProtectionPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.safezoneprotection";
    public const string PluginName = "InfiniSafeZoneProtection";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private const byte HealthCorrectionEventCode = 77;
    private static bool _callbackRegistered;
    private static readonly IOnEventCallback EventCallback = new HealthCorrectionCallback();

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar>? PlayerAvatarRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<PlayerHealth, int>? HealthRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InTruckRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inTruck");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InExtractionPointRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inExtractionPoint");

    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>? ImpactPhysGrabObjectRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>("physGrabObject");

    private static readonly Color IndicatorAccentColor = new Color(0.4f,   0.95f,  0.7f,   0.95f);

    private static InfiniHud.HudPanel? _indicatorPanel;
    private static Image?              _shieldImage;
    private static Sprite?             _shieldSprite;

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

        if (PlayerAvatarRef == null || InTruckRef == null || InExtractionPointRef == null)
        {
            Log.Error("Critical field references failed — mod will not function");
            return;
        }

        new Harmony(PluginGuid).PatchAll(typeof(InfiniSafeZoneProtectionPlugin).Assembly);
        InfiniRuntimeHost.RegisterUpdate(EnsureCallback);
        InfiniRuntimeHost.RegisterUpdate(UpdateIndicator);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void EnsureCallback()
    {
        if (PhotonNetwork.NetworkingClient == null)
        {
            _callbackRegistered = false;
            return;
        }
        if (_callbackRegistered) return;
        PhotonNetwork.AddCallbackTarget(EventCallback);
        _callbackRegistered = true;
        Log.Debug("Photon health correction callback registered");
    }

    /// <summary>
    /// Prefix check: returns whether damage should proceed, and captures pre-damage health.
    /// For the host's own player in a safe zone, returns false (blocks Hurt entirely).
    /// For remote players in a safe zone, returns true (lets Hurt run) but sets savedHealth
    /// so the postfix can restore it and send a correction to the client.
    /// </summary>
    internal static bool BeforePlayerDamage(PlayerHealth playerHealth, out int savedHealth)
    {
        savedHealth = -1;
        if (playerHealth is null || _enabled?.Value != true) return true;
        if (PlayerAvatarRef is null || InTruckRef is null || InExtractionPointRef is null) return true;
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return true;

        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar is null) return true;

        var rvc = avatar.RoomVolumeCheck;
        if (rvc is null) return true;

        var inTruck = InTruckRef(rvc);
        var inExtraction = InExtractionPointRef(rvc);

        if (!ShouldBlock(inTruck, inExtraction, _protectTruck!.Value, _protectExtraction!.Value))
            return true;

        if (IsLocalPlayer(playerHealth))
        {
            Log.Debug($"Blocked local player damage in safe zone (truck={inTruck}, extraction={inExtraction})");
            return false;
        }

        if (HealthRef != null)
            savedHealth = HealthRef(playerHealth);
        Log.Debug($"Will restore remote player health after damage in safe zone (truck={inTruck}, extraction={inExtraction})");
        return true;
    }

    /// <summary>
    /// Postfix: if savedHealth was captured, restore the host-side health and
    /// send a correction event to the owning client.
    /// </summary>
    internal static void AfterPlayerDamage(PlayerHealth playerHealth, int savedHealth)
    {
        if (savedHealth < 0 || playerHealth is null || HealthRef is null) return;

        HealthRef(playerHealth) = savedHealth;

        if (!PhotonNetwork.InRoom || PlayerAvatarRef is null) return;
        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar is null) return;
        var pv = avatar.GetComponentInParent<PhotonView>() ?? avatar.GetComponent<PhotonView>();
        if (pv is null) return;

        var data = new object[] { pv.ViewID, savedHealth };
        PhotonNetwork.RaiseEvent(
            HealthCorrectionEventCode,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable);
        Log.Debug($"Sent health correction {savedHealth} to viewId={pv.ViewID}");
    }

    private static bool IsLocalPlayer(PlayerHealth playerHealth)
    {
        if (PlayerAvatarRef == null) return true;
        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar == null) return true;
        var pv = avatar.GetComponentInParent<PhotonView>() ?? avatar.GetComponent<PhotonView>();
        return pv == null || pv.IsMine;
    }

    private static void HandleHealthCorrectionEvent(EventData photonEvent)
    {
        if (photonEvent.Code != HealthCorrectionEventCode) return;
        if (photonEvent.CustomData is not object[] data || data.Length < 2) return;
        if (data[0] is not int viewId || data[1] is not int correctedHealth) return;
        if (HealthRef == null) return;

        var localAvatar = PlayerController.instance?.playerAvatarScript;
        if (localAvatar == null) return;
        var localView = localAvatar.GetComponentInParent<PhotonView>()
                     ?? localAvatar.GetComponent<PhotonView>();
        if (localView == null || localView.ViewID != viewId) return;

        var localHealth = localAvatar.playerHealth;
        if (localHealth == null) return;

        HealthRef(localHealth) = correctedHealth;
    }

    internal static bool ShouldAllowPlayerDamage(PlayerHealth playerHealth)
    {
        if (playerHealth is null || _enabled?.Value != true) return true;
        if (PlayerAvatarRef is null || InTruckRef is null || InExtractionPointRef is null) return true;
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return true;

        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar is null) return true;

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
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return true;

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
    // Protection indicator HUD — shield icon, bottom-left
    // -------------------------------------------------------------------------

    private static float ShieldHalfWidth(float py)
    {
        if (py < -0.55f)
        {
            float t = (py + 1f) / 0.45f;
            return 0.05f + 0.40f * Mathf.Sqrt(Mathf.Max(0f, t));
        }
        if (py < 0.15f)
            return 0.45f;
        float fade = 1f - Mathf.Pow((py - 0.15f) / 0.85f, 1.8f);
        return 0.45f * Mathf.Max(0f, fade);
    }

    private static Sprite GetShieldSprite()
    {
        if (_shieldSprite != null) return _shieldSprite;

        const int sz = 128;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        const float border = 0.07f;
        const float aa = 2.5f / sz;

        for (var y = 0; y < sz; y++)
        {
            float py = (y / (float)(sz - 1)) * 2f - 1f;
            for (var x = 0; x < sz; x++)
            {
                float px = (x / (float)(sz - 1)) * 2f - 1f;
                float hw = ShieldHalfWidth(py);
                float d = Mathf.Abs(px) - hw;
                float outer = 1f - Mathf.Clamp01(d / aa + 0.5f);
                float inner = Mathf.Clamp01((d + border) / aa + 0.5f);

                float fillGrad = 0.25f + 0.15f * (1f - Mathf.Abs(px) / Mathf.Max(hw, 0.01f));
                float fill = outer * (1f - inner) * 0.95f + outer * inner * fillGrad;

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, fill));
            }
        }

        tex.Apply();
        _shieldSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 1f);
        return _shieldSprite;
    }

    private static void EnsureIndicatorPanel()
    {
        if (_indicatorPanel != null && _indicatorPanel.Root != null) return;
        _indicatorPanel = null;
        _shieldImage = null;

        _indicatorPanel = InfiniHud.CreatePanel("SafeZoneIndicator", HudAnchor.BottomLeft,
            new Vector2(48f, 48f), new Vector2(16f, 16f));
        if (_indicatorPanel == null) return;

        var iconGo = new GameObject("InfiniHud.SafeZoneIndicator.Shield");
        iconGo.transform.SetParent(_indicatorPanel.Root.transform, false);
        var iconRt = iconGo.AddComponent<RectTransform>();
        iconRt.sizeDelta = new Vector2(36f, 36f);
        iconRt.anchoredPosition = Vector2.zero;
        _shieldImage = iconGo.AddComponent<Image>();
        _shieldImage.sprite = GetShieldSprite();
        _shieldImage.color = IndicatorAccentColor;
        _shieldImage.raycastTarget = false;

        _indicatorPanel.SetVisible(false);
        Log.Debug("SafeZoneIndicator shield panel created");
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

    private sealed class HealthCorrectionCallback : IOnEventCallback
    {
        public void OnEvent(EventData photonEvent)
        {
            try { HandleHealthCorrectionEvent(photonEvent); }
            catch (Exception ex) { Log.Error("HealthCorrectionEvent callback failed", ex); }
        }
    }
}
