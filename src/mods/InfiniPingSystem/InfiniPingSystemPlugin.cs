using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace InfiniPingSystem;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniPingSystemPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.pingsystem";
    public const string PluginName = "InfiniPingSystem";
    public const string PluginVersion = "0.1.0";
    private const byte WorldPingEventCode = 72;

    internal static InfiniLog Log { get; private set; } = null!;

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _worldPingEnabled;
    private static ConfigEntry<KeyboardShortcut>? _worldPingKey;
    private static ConfigEntry<float>? _radialWheelDelay;
    private static ConfigEntry<float>? _radialWheelRadius;
    private static ConfigEntry<float>? _radialWheelDeadZone;
    private static ConfigEntry<float>? _worldPingRange;
    private static ConfigEntry<float>? _worldPingCooldown;
    private static ConfigEntry<float>? _worldPingDuration;
    private static ConfigEntry<bool>? _followTargetedObjects;
    private static ConfigEntry<float>? _followMarkerOffsetY;
    private static ConfigEntry<float>? _pingAmount;
    private static ConfigEntry<float>? _pingFrequency;
    private static ConfigEntry<float>? _pingDuration;
    private static ConfigEntry<float>? _maxPingAmount;
    private static ConfigEntry<float>? _maxPingFrequency;
    private static ConfigEntry<float>? _maxPingDuration;
    private static ConfigEntry<bool>? _pingAudioEnabled;
    private static ConfigEntry<float>? _pingAudioVolume;

    private static readonly List<WorldPingMarker> WorldPings = new();

    // Cached audio clips per ping type
    private static readonly Dictionary<string, AudioClip> PingAudioClips = new(StringComparer.Ordinal);
    private static AudioSource? _audioSource;
    private static readonly string[] PingTypes = { "GO", "DANGER", "ITEM", "DOOR", "ENEMY", "CART", "EXTRACT" };
    private static bool _loggedOverride;
    private static bool _callbackRegistered;
    private static float _lastWorldPingTime = -999f;
    private static int _selectedPingTypeIndex;
    private static bool _pingKeyHeld;
    private static bool _wheelVisible;
    private static float _pingKeyDownTime;
    private static Vector2 _wheelCenter;
    private static int? _hoveredPingTypeIndex;
    private static Vector3 _savedPingPosition;
    private static bool _hasSavedPingPosition;
    private static int _savedFollowViewId;
    private static float _savedFollowOffsetY;
    private static CursorLockMode _savedCursorLockMode;
    private static bool _savedCursorVisible;

    // Canvas wheel elements
    private static InfiniHud.HudPanel? _wheelPanel;
    private static Image? _wheelBgImage;
    private static Image? _centerDot;
    private static readonly Image?[] WheelSectionBgs = new Image?[PingTypes.Length];
    private static readonly TextMeshProUGUI?[] WheelLabels = new TextMeshProUGUI?[PingTypes.Length];

    // Canvas marker elements
    private static InfiniHud.HudPanel? _markerPanel;
    private static readonly List<PingMarkerUI> _markerPool = new();

    private sealed class PingMarkerUI
    {
        public GameObject Root = null!;
        public Image BgImage = null!;
        public Image AccentImage = null!;
        public Image ArrowImage = null!;
        public TextMeshProUGUI TypeText = null!;
        public TextMeshProUGUI DistText = null!;
        public TextMeshProUGUI OwnerText = null!;
        public CanvasGroup Group = null!;
    }

    private static readonly Color MarkerBgColor = new(0.03f, 0.035f, 0.038f, 0.82f);
    private static readonly Color MarkerGoColor = new(0.45f, 0.95f, 0.58f, 0.95f);
    private static readonly Color MarkerDangerColor = new(1f, 0.32f, 0.27f, 0.95f);
    private static readonly Color MarkerItemColor = new(1f, 0.76f, 0.30f, 0.95f);
    private static readonly Color MarkerUtilityColor = new(0.36f, 0.78f, 1f, 0.95f);

    private static readonly IOnEventCallback EventCallback = new WorldPingEventCallback();

    private static Camera? _cachedCamera;
    private static int _cameraFrame = -1;

    private static readonly Color ColorNormal = new(0.65f, 0.7f, 0.72f, 0.95f);
    private static readonly Color ColorSelected = new(1f, 0.76f, 0.30f, 1f);
    private static readonly Color SectionNormal = new(0.08f, 0.09f, 0.10f, 0.85f);
    private static readonly Color SectionSelected = new(0.15f, 0.45f, 0.95f, 0.92f);

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        try
        {
            _enabled = Config.Bind("PingSystem", "Enabled", true, "Enable Ping Plus for built-in item pings.");
            Log.Config("Enabled", _enabled.Value);
            _worldPingEnabled = Config.Bind("PingSystem", "WorldPingEnabled", true, "Enable networked world pings via raycast.");
            Log.Config("WorldPingEnabled", _worldPingEnabled.Value);
            _worldPingKey = Config.Bind("PingSystem", "WorldPingKey", new KeyboardShortcut(KeyCode.Mouse2), "Key for world pings.");
            Log.Config("WorldPingKey", _worldPingKey.Value);
            _radialWheelDelay = Config.Bind("PingSystem", "RadialWheelDelay", 0.2f, new ConfigDescription("Hold duration before radial wheel opens.", new AcceptableValueRange<float>(0f, 2f)));
            Log.Config("RadialWheelDelay", _radialWheelDelay.Value);
            _radialWheelRadius = Config.Bind("PingSystem", "RadialWheelRadius", 120f, new ConfigDescription("Screen radius for radial wheel labels.", new AcceptableValueRange<float>(60f, 300f)));
            Log.Config("RadialWheelRadius", _radialWheelRadius.Value);
            _radialWheelDeadZone = Config.Bind("PingSystem", "RadialWheelDeadZone", 30f, new ConfigDescription("Mouse dead zone around radial wheel center.", new AcceptableValueRange<float>(0f, 150f)));
            Log.Config("RadialWheelDeadZone", _radialWheelDeadZone.Value);
            _worldPingRange = Config.Bind("PingSystem", "WorldPingRange", 80f, new ConfigDescription("Max raycast distance for world pings.", new AcceptableValueRange<float>(5f, 500f)));
            Log.Config("WorldPingRange", _worldPingRange.Value);
            _worldPingCooldown = Config.Bind("PingSystem", "WorldPingCooldown", 1f, new ConfigDescription("Cooldown between world pings.", new AcceptableValueRange<float>(0f, 30f)));
            Log.Config("WorldPingCooldown", _worldPingCooldown.Value);
            _worldPingDuration = Config.Bind("PingSystem", "WorldPingDuration", 6f, new ConfigDescription("How long world pings remain visible.", new AcceptableValueRange<float>(1f, 60f)));
            Log.Config("WorldPingDuration", _worldPingDuration.Value);
            _followTargetedObjects = Config.Bind("PingSystem", "FollowTargetedObjects", true, "Attach pings to Photon-backed objects.");
            Log.Config("FollowTargetedObjects", _followTargetedObjects.Value);
            _followMarkerOffsetY = Config.Bind("PingSystem", "FollowMarkerOffsetY", 0.5f, new ConfigDescription("Vertical offset for object-following pings.", new AcceptableValueRange<float>(0f, 5f)));
            Log.Config("FollowMarkerOffsetY", _followMarkerOffsetY.Value);
            _pingAmount = Config.Bind("PingSystem", "ItemPingAmount", 1.35f, new ConfigDescription("Visual amount for item pings.", new AcceptableValueRange<float>(0f, 10f)));
            Log.Config("ItemPingAmount", _pingAmount.Value);
            _pingFrequency = Config.Bind("PingSystem", "ItemPingFrequency", 10f, new ConfigDescription("Visual frequency for item pings.", new AcceptableValueRange<float>(0f, 25f)));
            Log.Config("ItemPingFrequency", _pingFrequency.Value);
            _pingDuration = Config.Bind("PingSystem", "ItemPingDuration", 1.5f, new ConfigDescription("Visual duration for item pings.", new AcceptableValueRange<float>(0f, 15f)));
            Log.Config("ItemPingDuration", _pingDuration.Value);
            _maxPingAmount = Config.Bind("PingSystem", "MaxItemPingAmount", 10f, new ConfigDescription("Safety cap for ping amount.", new AcceptableValueRange<float>(0f, 25f)));
            Log.Config("MaxItemPingAmount", _maxPingAmount.Value);
            _maxPingFrequency = Config.Bind("PingSystem", "MaxItemPingFrequency", 25f, new ConfigDescription("Safety cap for ping frequency.", new AcceptableValueRange<float>(0f, 50f)));
            Log.Config("MaxItemPingFrequency", _maxPingFrequency.Value);
            _maxPingDuration = Config.Bind("PingSystem", "MaxItemPingDuration", 15f, new ConfigDescription("Safety cap for ping duration.", new AcceptableValueRange<float>(0f, 60f)));
            Log.Config("MaxItemPingDuration", _maxPingDuration.Value);
            _pingAudioEnabled = Config.Bind("PingSystem", "PingAudioEnabled", true, "Play a short tone when a world ping is created or received.");
            Log.Config("PingAudioEnabled", _pingAudioEnabled.Value);
            _pingAudioVolume = Config.Bind("PingSystem", "PingAudioVolume", 0.35f, new ConfigDescription("Volume of the ping audio tone.", new AcceptableValueRange<float>(0f, 1f)));
            Log.Config("PingAudioVolume", _pingAudioVolume.Value);
        }
        catch (Exception ex)
        {
            Log.Error("Failed to bind config entries", ex);
            return;
        }

        try
        {
            new Harmony(PluginGuid).PatchAll(typeof(InfiniPingSystemPlugin).Assembly);
            Log.Debug("Harmony patches applied");
        }
        catch (Exception ex)
        {
            Log.Error("Harmony PatchAll failed", ex);
        }

        InfiniRuntimeHost.RegisterUpdate(UpdateRuntime);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    private static void UpdateRuntime()
    {
        if (_enabled?.Value != true) return;

        if (!_callbackRegistered)
        {
            if (PhotonNetwork.NetworkingClient == null) goto skipCallback;
            try
            {
                PhotonNetwork.AddCallbackTarget(EventCallback);
                _callbackRegistered = true;
                Log.Debug("Photon event callback registered");
            }
            catch (Exception ex)
            {
                Log.Error("Failed to register Photon callback", ex);
            }
        }
        else if (PhotonNetwork.NetworkingClient == null)
        {
            _callbackRegistered = false;
        }
        skipCallback:

        TickWorldPings();

        if (GetCamera() == null) return;

        try { UpdateMarkers(); }
        catch (Exception ex) { Log.Error("UpdateMarkers failed", ex); }

        if (_worldPingEnabled?.Value != true)
        {
            HideWheel();
            return;
        }

        try { HandleWorldPingInput(); }
        catch (Exception ex)
        {
            Log.Error("HandleWorldPingInput failed", ex);
            HideWheel();
            _pingKeyHeld = false;
        }
    }

    private static Camera? GetCamera()
    {
        var frame = Time.frameCount;
        if (frame != _cameraFrame)
        {
            _cachedCamera = Camera.main;
            _cameraFrame = frame;
        }
        return _cachedCamera;
    }

    private static void HandleWorldPingInput()
    {
        if (!IsInGameplay())
        {
            if (_pingKeyHeld)
            {
                HideWheel();
                _pingKeyHeld = false;
            }
            return;
        }

        var shortcut = _worldPingKey?.Value;
        if (shortcut is null) return;

        if (!_pingKeyHeld && shortcut.Value.IsPressed())
        {
            _pingKeyHeld = true;
            _wheelVisible = false;
            _pingKeyDownTime = Time.time;
            _wheelCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
            _hasSavedPingPosition = TryGetPingTarget(out _savedPingPosition, out _savedFollowViewId, out _savedFollowOffsetY);
        }

        if (!_pingKeyHeld) return;

        if (!_wheelVisible && Time.time - _pingKeyDownTime >= Mathf.Max(0, _radialWheelDelay?.Value ?? 0.2f))
            ShowWheel();

        if (_wheelVisible)
            UpdateWheelSelection();

        var keyUp = shortcut.Value.IsUp() || IsMainKeyReleased(shortcut.Value.MainKey);
        if (!keyUp) return;

        var selectedIndex = _wheelVisible ? _hoveredPingTypeIndex : 0;
        var hasPosition = _hasSavedPingPosition;
        var position = _savedPingPosition;
        HideWheel();
        _pingKeyHeld = false;
        _hasSavedPingPosition = false;

        if (!selectedIndex.HasValue) return;
        if (hasPosition)
            TryCreateWorldPing(position, PingTypes[Mathf.Clamp(selectedIndex.Value, 0, PingTypes.Length - 1)], _savedFollowViewId, _savedFollowOffsetY);
    }

    private static bool IsMainKeyReleased(KeyCode key)
    {
        return key switch
        {
            KeyCode.Mouse0 => Input.GetMouseButtonUp(0),
            KeyCode.Mouse1 => Input.GetMouseButtonUp(1),
            KeyCode.Mouse2 => Input.GetMouseButtonUp(2),
            _ => Input.GetKeyUp(key)
        };
    }

    private static bool IsInGameplay()
    {
        if (_wheelVisible || _pingKeyHeld) return true;
        if (Cursor.lockState != CursorLockMode.Locked) return false;
        return GameState.IsInLevel() || GameState.IsInArena() || GameState.IsInShop();
    }

    internal static void ResolveItemPing(ref float amount, ref float frequency, ref float time)
    {
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("item-ping-disabled", "Item ping override disabled; skipping");
            return;
        }
        var maxA = _maxPingAmount?.Value ?? 10f;
        var maxF = _maxPingFrequency?.Value ?? 25f;
        var maxD = _maxPingDuration?.Value ?? 15f;
        amount = Mathf.Clamp(_pingAmount?.Value ?? amount, 0, maxA);
        frequency = Mathf.Clamp(_pingFrequency?.Value ?? frequency, 0, maxF);
        time = Mathf.Clamp(_pingDuration?.Value ?? time, 0, maxD);
        if (!_loggedOverride)
        {
            Log.Info("Applied Ping Plus settings to built-in item pings.");
            _loggedOverride = true;
        }
    }

    private static bool TryCreateWorldPing(Vector3 position, string pingType, int followViewId, float offsetY)
    {
        var cooldown = _worldPingCooldown?.Value ?? 1f;
        var duration = _worldPingDuration?.Value ?? 6f;
        if (Time.time - _lastWorldPingTime < cooldown)
        {
            Log.Debug($"World ping on cooldown ({cooldown - (Time.time - _lastWorldPingTime):F2}s remaining)");
            return false;
        }

        _lastWorldPingTime = Time.time;
        var ownerName = GetLocalPlayerName();
        WorldPings.Add(new WorldPingMarker(position, ownerName, pingType, Time.time + duration, followViewId, offsetY));
        PlayPingAudio(pingType, isLocal: true);
        Log.Info($"World ping created: type={pingType} owner={ownerName} followViewId={followViewId} pos={position}");

        try
        {
            if (PhotonNetwork.InRoom)
            {
                var data = new object[] { position.x, position.y, position.z, duration, ownerName, pingType, followViewId, offsetY };
                PhotonNetwork.RaiseEvent(WorldPingEventCode, data,
                    new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
                Log.Debug($"World ping broadcast to room: type={pingType}");
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to broadcast world ping via Photon", ex);
        }

        return true;
    }

    private static bool TryGetPingTarget(out Vector3 position, out int followViewId, out float offsetY)
    {
        position = default;
        followViewId = 0;
        offsetY = 0;

        try
        {
            var camera = GetCamera();
            if (camera == null) return false;

            var range = Mathf.Max(0, _worldPingRange?.Value ?? 80f);
            var ray = new Ray(camera.transform.position, camera.transform.forward);
            if (Physics.Raycast(ray, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
            {
                position = hit.point;
                if (_followTargetedObjects?.Value == true)
                {
                    var pv = hit.collider.GetComponentInParent<PhotonView>();
                    if (pv != null)
                    {
                        followViewId = pv.ViewID;
                        offsetY = Mathf.Max(0, _followMarkerOffsetY?.Value ?? 0.5f);
                    }
                }
                return true;
            }
            position = ray.GetPoint(range);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error("TryGetPingTarget failed", ex);
            return false;
        }
    }

    private static void HandleWorldPingEvent(EventData photonEvent)
    {
        try
        {
            if (photonEvent.Code != WorldPingEventCode || photonEvent.CustomData is not object[] data) return;
            if (data.Length < 6) return;
            if (data[0] is not float x || data[1] is not float y || data[2] is not float z || data[3] is not float dur) return;
            if (float.IsNaN(x) || float.IsNaN(y) || float.IsNaN(z) || float.IsNaN(dur)) return;

            var maxCoord = Mathf.Max(100f, _worldPingRange?.Value ?? 80f) * 4f;
            if (Mathf.Abs(x) > maxCoord || Mathf.Abs(y) > maxCoord || Mathf.Abs(z) > maxCoord) return;

            var ownerName = (data[4] as string)?.Trim() ?? "remote";
            if (ownerName.Length > 12) ownerName = ownerName.Substring(0, 12);
            var pingType = ((data[5] as string)?.Trim().ToUpperInvariant()) ?? "PING";
            if (pingType.Length > 12) pingType = pingType.Substring(0, 12);
            var followViewId = data.Length > 6 && data[6] is int vid && vid > 0 ? vid : 0;
            var oY = data.Length > 7 && data[7] is float yOff && !float.IsNaN(yOff) ? Mathf.Max(0, yOff) : 0f;
            var maxDur = _worldPingDuration?.Value ?? 6f;
            var clampedDur = Mathf.Clamp(dur, 0.1f, Mathf.Max(0.1f, maxDur));

            WorldPings.Add(new WorldPingMarker(new Vector3(x, y, z), ownerName, pingType, Time.time + clampedDur, followViewId, oY));
            PlayPingAudio(pingType, isLocal: false);
            Log.Debug($"Remote world ping received: type={pingType} owner={ownerName} followViewId={followViewId}");
        }
        catch (Exception ex)
        {
            Log.Error("HandleWorldPingEvent failed", ex);
        }
    }

    private static void TickWorldPings()
    {
        var now = Time.time;
        for (var i = WorldPings.Count - 1; i >= 0; i--)
            if (WorldPings[i].ExpiresAt <= now)
                WorldPings.RemoveAt(i);
    }

    private static string GetLocalPlayerName() => PhotonNetwork.LocalPlayer?.NickName ?? "local";

    // --- Canvas radial wheel ---

    private static bool EnsureWheelPanel()
    {
        if (_wheelPanel != null && _wheelPanel.Root != null) return true;

        _wheelBgImage = null;
        _centerDot = null;
        Array.Clear(WheelSectionBgs, 0, WheelSectionBgs.Length);
        Array.Clear(WheelLabels, 0, WheelLabels.Length);

        _wheelPanel = InfiniHud.CreatePanel("PingWheel", HudAnchor.Center, new Vector2(0, 0));
        if (_wheelPanel == null) return false;

        var radius = Mathf.Max(60f, _radialWheelRadius?.Value ?? 120f);
        var bgSize = (radius + 50f) * 2f;

        _wheelBgImage = InfiniHud.CreateImage(_wheelPanel, "BG", new Color(0f, 0f, 0f, 0.6f),
            size: new Vector2(bgSize, bgSize));

        _centerDot = InfiniHud.CreateImage(_wheelPanel, "Center", new Color(0.5f, 0.5f, 0.5f, 0.4f),
            size: new Vector2(20f, 20f));

        for (var i = 0; i < PingTypes.Length; i++)
        {
            var angle = 360f / PingTypes.Length * i * Mathf.Deg2Rad;
            var offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            var sectionSize = new Vector2(72f, 36f);

            WheelSectionBgs[i] = InfiniHud.CreateImage(_wheelPanel, $"Sec{i}", SectionNormal,
                size: sectionSize, localPosition: offset);

            WheelLabels[i] = InfiniHud.CreateText(_wheelPanel, $"Lbl{i}", PingTypes[i],
                fontSize: 16, color: ColorNormal, alignment: TextAlignmentOptions.Center,
                size: sectionSize, localPosition: offset);
        }

        _wheelPanel.SetVisible(false);
        Log.Debug("Canvas radial wheel created");
        return true;
    }

    private static void ShowWheel()
    {
        _wheelVisible = true;
        _hoveredPingTypeIndex = null;
        _savedCursorLockMode = Cursor.lockState;
        _savedCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EnsureWheelPanel())
            _wheelPanel!.SetVisible(true);

        UpdateWheelSelection();
    }

    private static void HideWheel()
    {
        if (!_wheelVisible) return;
        _wheelVisible = false;
        _hoveredPingTypeIndex = null;
        Cursor.lockState = _savedCursorLockMode;
        Cursor.visible = _savedCursorVisible;

        if (_wheelPanel != null && _wheelPanel.Root != null)
            _wheelPanel.SetVisible(false);
    }

    private static void UpdateWheelSelection()
    {
        var mouse = Input.mousePosition;
        var dx = mouse.x - _wheelCenter.x;
        var dy = mouse.y - _wheelCenter.y;
        var deadZone = _radialWheelDeadZone?.Value ?? 30f;
        var dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist < Math.Max(0, deadZone))
        {
            _hoveredPingTypeIndex = null;
            UpdateWheelVisuals(-1);
            return;
        }
        var angle = Math.Atan2(dy, dx) * (180d / Math.PI);
        if (angle < 0) angle += 360d;
        var sectionSize = 360d / PingTypes.Length;
        var shifted = (angle + sectionSize / 2d) % 360d;
        var index = (int)Math.Floor(shifted / sectionSize);
        _hoveredPingTypeIndex = index;
        _selectedPingTypeIndex = Mathf.Clamp(index, 0, PingTypes.Length - 1);
        UpdateWheelVisuals(_selectedPingTypeIndex);
    }

    private static void UpdateWheelVisuals(int selectedIndex)
    {
        for (var i = 0; i < PingTypes.Length; i++)
        {
            var selected = i == selectedIndex;
            if (WheelSectionBgs[i] != null)
                WheelSectionBgs[i]!.color = selected ? SectionSelected : SectionNormal;
            if (WheelLabels[i] != null)
            {
                WheelLabels[i]!.color = selected ? ColorSelected : ColorNormal;
                WheelLabels[i]!.fontSize = selected ? 20 : 16;
                WheelLabels[i]!.fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
            }
        }

        if (_centerDot != null)
            _centerDot.color = selectedIndex < 0
                ? new Color(1f, 0.76f, 0.30f, 0.6f)
                : new Color(0.5f, 0.5f, 0.5f, 0.4f);
    }

    // --- Canvas world ping markers ---

    private static void EnsureMarkerPanel()
    {
        if (_markerPanel != null && _markerPanel.Root != null) return;

        _markerPool.Clear();
        _markerPanel = InfiniHud.CreatePanel("PingMarkers", HudAnchor.BottomLeft, Vector2.zero);
        if (_markerPanel == null) return;

        var rt = _markerPanel.Root.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        Log.Debug("Canvas marker panel created");
    }

    private static PingMarkerUI GetOrCreateMarkerUI(int index)
    {
        if (index < _markerPool.Count)
            return _markerPool[index];

        var marker = new PingMarkerUI();
        var font = InfiniHud.GetGameFont();

        marker.Root = new GameObject($"PingMarker_{index}");
        marker.Root.transform.SetParent(_markerPanel!.Root.transform, false);
        var rootRt = marker.Root.AddComponent<RectTransform>();
        rootRt.sizeDelta = new Vector2(140f, 48f);
        rootRt.pivot = new Vector2(0.5f, 0f);
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.zero;

        marker.Group = marker.Root.AddComponent<CanvasGroup>();

        // Background
        var bgObj = new GameObject("BG");
        bgObj.transform.SetParent(marker.Root.transform, false);
        var bgRt = bgObj.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        marker.BgImage = bgObj.AddComponent<Image>();
        marker.BgImage.color = MarkerBgColor;
        marker.BgImage.raycastTarget = false;

        // Left accent stripe
        var accentObj = new GameObject("Accent");
        accentObj.transform.SetParent(marker.Root.transform, false);
        var accentRt = accentObj.AddComponent<RectTransform>();
        accentRt.anchorMin = Vector2.zero;
        accentRt.anchorMax = new Vector2(0f, 1f);
        accentRt.offsetMin = Vector2.zero;
        accentRt.offsetMax = new Vector2(3f, 0f);
        marker.AccentImage = accentObj.AddComponent<Image>();
        marker.AccentImage.raycastTarget = false;

        // Bottom arrow (triangle indicator pointing down)
        var arrowObj = new GameObject("Arrow");
        arrowObj.transform.SetParent(marker.Root.transform, false);
        var arrowRt = arrowObj.AddComponent<RectTransform>();
        arrowRt.anchorMin = new Vector2(0.5f, 0f);
        arrowRt.anchorMax = new Vector2(0.5f, 0f);
        arrowRt.pivot = new Vector2(0.5f, 1f);
        arrowRt.sizeDelta = new Vector2(10f, 6f);
        arrowRt.anchoredPosition = new Vector2(0f, 0f);
        marker.ArrowImage = arrowObj.AddComponent<Image>();
        marker.ArrowImage.color = MarkerBgColor;
        marker.ArrowImage.raycastTarget = false;

        // Ping type label — top row, colored by type
        var typeObj = new GameObject("TypeText");
        typeObj.transform.SetParent(marker.Root.transform, false);
        var typeRt = typeObj.AddComponent<RectTransform>();
        typeRt.anchorMin = new Vector2(0f, 0.55f);
        typeRt.anchorMax = new Vector2(0.6f, 1f);
        typeRt.offsetMin = new Vector2(10f, 0f);
        typeRt.offsetMax = new Vector2(0f, -3f);
        marker.TypeText = typeObj.AddComponent<TextMeshProUGUI>();
        if (font != null) marker.TypeText.font = font;
        marker.TypeText.fontSize = 13;
        marker.TypeText.fontStyle = FontStyles.Bold;
        marker.TypeText.color = Color.white;
        marker.TypeText.alignment = TextAlignmentOptions.Left;
        marker.TypeText.enableWordWrapping = false;
        marker.TypeText.overflowMode = TextOverflowModes.Ellipsis;
        marker.TypeText.raycastTarget = false;

        // Distance — top row, right-aligned
        var distObj = new GameObject("DistText");
        distObj.transform.SetParent(marker.Root.transform, false);
        var distRt = distObj.AddComponent<RectTransform>();
        distRt.anchorMin = new Vector2(0.55f, 0.55f);
        distRt.anchorMax = Vector2.one;
        distRt.offsetMin = new Vector2(0f, 0f);
        distRt.offsetMax = new Vector2(-8f, -3f);
        marker.DistText = distObj.AddComponent<TextMeshProUGUI>();
        if (font != null) marker.DistText.font = font;
        marker.DistText.fontSize = 12;
        marker.DistText.color = new Color(0.75f, 0.80f, 0.83f, 0.95f);
        marker.DistText.alignment = TextAlignmentOptions.Right;
        marker.DistText.enableWordWrapping = false;
        marker.DistText.overflowMode = TextOverflowModes.Overflow;
        marker.DistText.raycastTarget = false;

        // Owner name — bottom row, dimmer
        var ownerObj = new GameObject("OwnerText");
        ownerObj.transform.SetParent(marker.Root.transform, false);
        var ownerRt = ownerObj.AddComponent<RectTransform>();
        ownerRt.anchorMin = Vector2.zero;
        ownerRt.anchorMax = new Vector2(1f, 0.5f);
        ownerRt.offsetMin = new Vector2(10f, 2f);
        ownerRt.offsetMax = new Vector2(-8f, 0f);
        marker.OwnerText = ownerObj.AddComponent<TextMeshProUGUI>();
        if (font != null) marker.OwnerText.font = font;
        marker.OwnerText.fontSize = 10;
        marker.OwnerText.color = new Color(0.55f, 0.60f, 0.64f, 0.9f);
        marker.OwnerText.alignment = TextAlignmentOptions.Left;
        marker.OwnerText.enableWordWrapping = false;
        marker.OwnerText.overflowMode = TextOverflowModes.Ellipsis;
        marker.OwnerText.raycastTarget = false;

        _markerPool.Add(marker);
        return marker;
    }

    private static void HideAllMarkers()
    {
        foreach (var m in _markerPool)
        {
            if (m.Root != null)
                m.Root.SetActive(false);
        }
    }

    private static void UpdateMarkers()
    {
        if (WorldPings.Count == 0 || GetCamera() == null)
        {
            HideAllMarkers();
            return;
        }
        EnsureMarkerPanel();
        if (_markerPanel == null) return;

        var camera = GetCamera()!;
        var now = Time.time;
        var activeIndex = 0;
        var parentRt = _markerPanel.Root.transform as RectTransform;

        foreach (var ping in WorldPings)
        {
            if (ping.ExpiresAt <= now) continue;
            var position = ping.ResolvePosition();
            var screen = camera.WorldToScreenPoint(position);
            if (screen.z <= 0) continue;

            var marker = GetOrCreateMarkerUI(activeIndex);
            if (marker.Root == null) continue;
            var rt = (RectTransform)marker.Root.transform;

            if (parentRt != null &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRt, new Vector2(screen.x, screen.y), null, out var localPoint))
            {
                rt.anchoredPosition = new Vector2(localPoint.x, localPoint.y + 12f);
            }
            else
            {
                rt.anchoredPosition = new Vector2(screen.x, screen.y + 12f);
            }

            var distance = Vector3.Distance(camera.transform.position, position);
            var remaining = ping.ExpiresAt - now;
            var alpha = Mathf.Clamp(remaining / Mathf.Min(1.5f, ping.DurationSeconds), 0.25f, 1f);
            var distanceFade = Mathf.Clamp01(1f - distance / 120f);
            alpha *= Mathf.Max(0.4f, distanceFade);

            var scale = Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(1f - distance / 80f));
            rt.localScale = new Vector3(scale, scale, 1f);

            var accentColor = GetMarkerColor(ping.PingType);
            var age = ping.DurationSeconds - remaining;
            if (age < 1f)
            {
                var pulse = 0.5f + 0.5f * Mathf.Sin(age * Mathf.PI * 6f);
                accentColor = Color.Lerp(accentColor, Color.white, pulse * 0.35f);
            }

            marker.Group.alpha = alpha;
            marker.TypeText.text = ping.PingType;
            marker.TypeText.color = accentColor;
            marker.DistText.text = ((int)Math.Round(Math.Max(0, distance))).ToString(CultureInfo.InvariantCulture) + "m";
            marker.OwnerText.text = ping.OwnerName;
            marker.AccentImage.color = accentColor;
            marker.ArrowImage.color = new Color(MarkerBgColor.r, MarkerBgColor.g, MarkerBgColor.b, MarkerBgColor.a * alpha);
            marker.Root.SetActive(true);
            activeIndex++;
        }

        for (var i = activeIndex; i < _markerPool.Count; i++)
        {
            if (_markerPool[i].Root != null)
                _markerPool[i].Root.SetActive(false);
        }
    }

    private static Color GetMarkerColor(string typeText) => typeText switch
    {
        "GO" => MarkerGoColor,
        "DANGER" or "ENEMY" => MarkerDangerColor,
        "ITEM" or "CART" => MarkerItemColor,
        _ => MarkerUtilityColor
    };

    private sealed class WorldPingMarker
    {
        private readonly Vector3 _fixedPosition;
        private readonly int _followViewId;
        private readonly float _offsetY;

        public WorldPingMarker(Vector3 position, string ownerName, string pingType, float expiresAt, int followViewId, float offsetY)
        {
            _fixedPosition = position;
            _followViewId = followViewId;
            _offsetY = offsetY;
            OwnerName = ownerName;
            PingType = string.IsNullOrWhiteSpace(pingType) ? "PING" : pingType;
            ExpiresAt = expiresAt;
            DurationSeconds = Mathf.Max(0.1f, expiresAt - Time.time);
        }

        public string OwnerName { get; }
        public string PingType { get; }
        public float ExpiresAt { get; }
        public float DurationSeconds { get; }

        public Vector3 ResolvePosition()
        {
            if (_followViewId > 0)
            {
                try
                {
                    var pv = PhotonView.Find(_followViewId);
                    if (pv != null)
                        return pv.transform.position + Vector3.up * _offsetY;
                }
                catch (Exception ex)
                {
                    Log.Error($"ResolvePosition failed for viewId={_followViewId}", ex);
                }
            }
            return _fixedPosition;
        }
    }

    private sealed class WorldPingEventCallback : IOnEventCallback
    {
        public void OnEvent(EventData photonEvent)
        {
            try
            {
                HandleWorldPingEvent(photonEvent);
            }
            catch (Exception ex)
            {
                Log.Error($"OnEvent callback failed for code={photonEvent.Code}", ex);
            }
        }
    }

    // --- Procedural ping audio ---

    private static void PlayPingAudio(string pingType, bool isLocal)
    {
        if (_pingAudioEnabled?.Value != true) return;

        try
        {
            EnsureAudioSource();
            if (_audioSource == null) return;

            var clip = GetOrCreateToneClip(pingType, isLocal);
            if (clip == null) return;

            _audioSource.PlayOneShot(clip, Mathf.Clamp01(_pingAudioVolume?.Value ?? 0.35f));
        }
        catch (Exception ex)
        {
            Log.Error("PlayPingAudio failed", ex);
        }
    }

    private static void EnsureAudioSource()
    {
        if (_audioSource != null) return;

        var go = new GameObject("InfiniPingAudio");
        UnityEngine.Object.DontDestroyOnLoad(go);
        _audioSource = go.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0f;
        _audioSource.playOnAwake = false;
        Log.Debug("Ping AudioSource created");
    }

    private static AudioClip? GetOrCreateToneClip(string pingType, bool isLocal)
    {
        var key = $"{pingType}_{(isLocal ? "local" : "remote")}";
        if (PingAudioClips.TryGetValue(key, out var existing))
            return existing;

        var (freq, duration, useDouble) = pingType switch
        {
            "DANGER" or "ENEMY" => (660f, 0.18f, true),
            "ITEM" or "CART"    => (880f, 0.12f, false),
            "EXTRACT"           => (1046f, 0.15f, false),
            _                   => (784f, 0.10f, false),
        };

        if (!isLocal) freq *= 0.85f;

        var clip = useDouble ? GenerateDoubleTone(key, freq, freq * 1.25f, duration) : GenerateTone(key, freq, duration);
        PingAudioClips[key] = clip;
        return clip;
    }

    private static AudioClip GenerateTone(string name, float frequency, float duration)
    {
        const int sampleRate = 44100;
        var sampleCount = Mathf.Max(1, (int)(sampleRate * duration));
        var samples = new float[sampleCount];

        for (var i = 0; i < sampleCount; i++)
        {
            var t = (float)i / sampleRate;
            var envelope = 1f - t / duration;
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.5f;
        }

        var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip GenerateDoubleTone(string name, float freq1, float freq2, float duration)
    {
        const int sampleRate = 44100;
        var halfSamples = Mathf.Max(1, (int)(sampleRate * duration * 0.5f));
        var totalSamples = halfSamples * 2;
        var gapSamples = (int)(sampleRate * 0.04f);
        var fullLength = totalSamples + gapSamples;
        var samples = new float[fullLength];

        for (var i = 0; i < halfSamples; i++)
        {
            var t = (float)i / sampleRate;
            var env = 1f - t / (duration * 0.5f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq1 * t) * env * 0.5f;
        }

        for (var i = 0; i < halfSamples; i++)
        {
            var t = (float)i / sampleRate;
            var env = 1f - t / (duration * 0.5f);
            samples[halfSamples + gapSamples + i] = Mathf.Sin(2f * Mathf.PI * freq2 * t) * env * 0.5f;
        }

        var clip = AudioClip.Create(name, fullLength, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
