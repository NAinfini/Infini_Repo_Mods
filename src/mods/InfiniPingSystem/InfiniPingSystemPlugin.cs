using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using REPOSuite.Core.Ping;
using UnityEngine;

namespace InfiniPingSystem;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniPingSystemPlugin : BaseUnityPlugin, IOnEventCallback
{
    public const string PluginGuid = "nainf.infini.pingsystem";
    public const string PluginName = "InfiniPingSystem";
    public const string PluginVersion = "0.1.0";
    private const byte WorldPingEventCode = 72;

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
    private static readonly List<WorldPingMarker> WorldPings = new();
    private static readonly string[] PingTypes = { "GO", "DANGER", "ITEM", "DOOR", "ENEMY", "CART", "EXTRACT" };
    private static bool _loggedOverride;
    private static float _lastWorldPingTime = -999f;
    private static int _selectedPingTypeIndex;
    private static bool _pingKeyHeld;
    private static bool _wheelVisible;
    private static float _pingKeyDownTime;
    private static Vector2 _wheelCenter;
    private static Vector3 _savedPingPosition;
    private static bool _hasSavedPingPosition;
    private static int _savedFollowViewId;
    private static float _savedFollowOffsetY;
    private static CursorLockMode _savedCursorLockMode;
    private static bool _savedCursorVisible;
    private static Texture2D? _wheelBackgroundTexture;
    private static Texture2D? _wheelSectionTexture;
    private static Texture2D? _wheelSelectedTexture;
    private static GUIStyle? _wheelLabelStyle;
    private static GUIStyle? _wheelSelectedLabelStyle;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniPingSystem", "Enabled", true, "Enable Ping Plus for built-in item pings.");
        _worldPingEnabled = Config.Bind("InfiniPingSystem", "WorldPingEnabled", true, "Enable networked world pings using a raycast from the local camera.");
        _worldPingKey = Config.Bind("InfiniPingSystem", "WorldPingKey", new KeyboardShortcut(KeyCode.Mouse2), "Key used for custom world pings.");
        _radialWheelDelay = Config.Bind("InfiniPingSystem", "RadialWheelDelay", 0.2f, new ConfigDescription("Hold duration before the custom ping radial wheel opens.", new AcceptableValueRange<float>(0f, 2f)));
        _radialWheelRadius = Config.Bind("InfiniPingSystem", "RadialWheelRadius", 120f, new ConfigDescription("Screen radius for custom ping radial wheel labels.", new AcceptableValueRange<float>(60f, 300f)));
        _radialWheelDeadZone = Config.Bind("InfiniPingSystem", "RadialWheelDeadZone", 30f, new ConfigDescription("Mouse dead zone around the radial wheel center.", new AcceptableValueRange<float>(0f, 150f)));
        _worldPingRange = Config.Bind("InfiniPingSystem", "WorldPingRange", 80f, new ConfigDescription("Maximum raycast distance for custom world pings.", new AcceptableValueRange<float>(5f, 500f)));
        _worldPingCooldown = Config.Bind("InfiniPingSystem", "WorldPingCooldown", 1f, new ConfigDescription("Cooldown between custom world pings.", new AcceptableValueRange<float>(0f, 30f)));
        _worldPingDuration = Config.Bind("InfiniPingSystem", "WorldPingDuration", 6f, new ConfigDescription("How long custom world pings remain visible.", new AcceptableValueRange<float>(1f, 60f)));
        _followTargetedObjects = Config.Bind("InfiniPingSystem", "FollowTargetedObjects", true, "Attach custom pings to Photon-backed objects hit by the ping raycast.");
        _followMarkerOffsetY = Config.Bind("InfiniPingSystem", "FollowMarkerOffsetY", 0.5f, new ConfigDescription("Vertical label offset for object-following pings.", new AcceptableValueRange<float>(0f, 5f)));
        _pingAmount = Config.Bind("InfiniPingSystem", "ItemPingAmount", 1.35f, new ConfigDescription("Visual amount for built-in item pings.", new AcceptableValueRange<float>(0f, 10f)));
        _pingFrequency = Config.Bind("InfiniPingSystem", "ItemPingFrequency", 10f, new ConfigDescription("Visual frequency for built-in item pings.", new AcceptableValueRange<float>(0f, 25f)));
        _pingDuration = Config.Bind("InfiniPingSystem", "ItemPingDuration", 1.5f, new ConfigDescription("Visual duration for built-in item pings.", new AcceptableValueRange<float>(0f, 15f)));
        _maxPingAmount = Config.Bind("InfiniPingSystem", "MaxItemPingAmount", 10f, new ConfigDescription("Safety cap for item ping visual amount.", new AcceptableValueRange<float>(0f, 25f)));
        _maxPingFrequency = Config.Bind("InfiniPingSystem", "MaxItemPingFrequency", 25f, new ConfigDescription("Safety cap for item ping visual frequency.", new AcceptableValueRange<float>(0f, 50f)));
        _maxPingDuration = Config.Bind("InfiniPingSystem", "MaxItemPingDuration", 15f, new ConfigDescription("Safety cap for item ping visual duration.", new AcceptableValueRange<float>(0f, 60f)));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniPingSystemPlugin).Assembly);
        PhotonNetwork.AddCallbackTarget(this);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Built-in item Ping Plus is active.");
    }

    private void OnDestroy()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
        _harmony?.UnpatchSelf();
    }

    private void Update()
    {
        TickWorldPings();

        if (_enabled?.Value != true || _worldPingEnabled?.Value != true)
        {
            HideWheel();
            return;
        }

        HandleWorldPingInput();
    }

    private void HandleWorldPingInput()
    {
        var shortcut = _worldPingKey?.Value;
        if (shortcut is null)
        {
            return;
        }

        if (!_pingKeyHeld && shortcut.Value.IsPressed())
        {
            _pingKeyHeld = true;
            _wheelVisible = false;
            _pingKeyDownTime = Time.time;
            _wheelCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
            _hasSavedPingPosition = TryGetPingTarget(out _savedPingPosition, out _savedFollowViewId, out _savedFollowOffsetY);
        }

        if (!_pingKeyHeld)
        {
            return;
        }

        if (!_wheelVisible && Time.time - _pingKeyDownTime >= Mathf.Max(0, _radialWheelDelay?.Value ?? 0.2f))
        {
            ShowWheel();
        }

        if (_wheelVisible)
        {
            UpdateWheelSelection();
        }

        if (!shortcut.Value.IsUp())
        {
            return;
        }

        var pingType = PingTypes[_wheelVisible ? _selectedPingTypeIndex : 0];
        var hasPosition = _hasSavedPingPosition;
        var position = _savedPingPosition;
        HideWheel();
        _pingKeyHeld = false;
        _hasSavedPingPosition = false;

        if (hasPosition)
        {
            TryCreateWorldPing(position, pingType, _savedFollowViewId, _savedFollowOffsetY);
        }
    }

    private void OnGUI()
    {
        DrawWheel();

        if (WorldPings.Count == 0 || Camera.main is null)
        {
            return;
        }

        var camera = Camera.main;
        var now = Time.time;
        foreach (var ping in WorldPings)
        {
            if (ping.ExpiresAt <= now)
            {
                continue;
            }

            var position = ping.ResolvePosition();
            var screen = camera.WorldToScreenPoint(position);
            if (screen.z <= 0)
            {
                continue;
            }

            var label = string.IsNullOrWhiteSpace(ping.OwnerName) ? ping.PingType : $"{ping.PingType} {ping.OwnerName}";
            var rect = new Rect(screen.x - 60f, Screen.height - screen.y - 12f, 120f, 24f);
            GUI.Label(rect, label);
        }
    }

    private static void DrawWheel()
    {
        if (!_wheelVisible)
        {
            return;
        }

        EnsureWheelGui();
        var radius = Mathf.Max(60f, _radialWheelRadius?.Value ?? 120f);
        var centerGui = new Vector2(_wheelCenter.x, Screen.height - _wheelCenter.y);
        GUI.DrawTexture(new Rect(centerGui.x - radius - 45f, centerGui.y - radius - 45f, (radius + 45f) * 2f, (radius + 45f) * 2f), _wheelBackgroundTexture);

        for (var i = 0; i < PingTypes.Length; i++)
        {
            var angle = (360f / PingTypes.Length) * i * Mathf.Deg2Rad;
            var offset = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle)) * radius;
            var selected = i == _selectedPingTypeIndex;
            var size = selected ? 78f : 66f;
            var rect = new Rect(centerGui.x + offset.x - (size / 2f), centerGui.y + offset.y - (size / 2f), size, size);
            GUI.DrawTexture(rect, selected ? _wheelSelectedTexture : _wheelSectionTexture);
            GUI.Label(rect, PingTypes[i], selected ? _wheelSelectedLabelStyle : _wheelLabelStyle);
        }
    }

    public void OnEvent(EventData photonEvent)
    {
        if (photonEvent.Code != WorldPingEventCode || photonEvent.CustomData is not object[] data || data.Length < 6)
        {
            return;
        }

        var position = new Vector3((float)data[0], (float)data[1], (float)data[2]);
        var duration = (float)data[3];
        var owner = data[4] as string ?? string.Empty;
        var pingType = data[5] as string ?? "PING";
        var followViewId = data.Length > 6 && data[6] is int viewId ? viewId : 0;
        var offsetY = data.Length > 7 && data[7] is float y ? y : 0;
        CreateWorldPing(position, owner, pingType, Time.time, duration, followViewId, offsetY);
    }

    internal static void ResolveItemPing(ref float amount, ref float frequency, ref float time)
    {
        var policy = new PingPolicy(
            _enabled?.Value == true,
            cooldownSeconds: 0,
            durationSeconds: _pingDuration?.Value ?? 1.5f,
            range: 0);

        var visual = policy.ResolveVisual(
            amount,
            frequency,
            time,
            _pingAmount?.Value ?? amount,
            _pingFrequency?.Value ?? frequency,
            _pingDuration?.Value ?? time,
            _maxPingAmount?.Value ?? 10f,
            _maxPingFrequency?.Value ?? 25f,
            _maxPingDuration?.Value ?? 15f);

        amount = visual.Amount;
        frequency = visual.Frequency;
        time = visual.Duration;

        if (_enabled?.Value == true && !_loggedOverride)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied Ping Plus settings to built-in item pings.");
            _loggedOverride = true;
        }
    }

    private static void RaiseWorldPing(Vector3 position, string pingType, float duration)
    {
        RaiseWorldPing(position, pingType, duration, followViewId: 0, offsetY: 0);
    }

    private static void RaiseWorldPing(Vector3 position, string pingType, float duration, int followViewId, float offsetY)
    {
        if (!PhotonNetwork.InRoom)
        {
            return;
        }

        var data = new object[] { position.x, position.y, position.z, duration, GetLocalPlayerName(), pingType, followViewId, offsetY };
        PhotonNetwork.RaiseEvent(
            WorldPingEventCode,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable);
    }

    private static void CreateWorldPing(Vector3 position, string ownerName, string pingType, float now, float duration)
    {
        CreateWorldPing(position, ownerName, pingType, now, duration, followViewId: 0, offsetY: 0);
    }

    private static void CreateWorldPing(Vector3 position, string ownerName, string pingType, float now, float duration, int followViewId, float offsetY)
    {
        WorldPings.Add(new WorldPingMarker(position, ownerName, pingType, now + Mathf.Max(0.1f, duration), followViewId, offsetY));
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"World ping {pingType}: {ownerName} at {position}.");
    }

    private static void TickWorldPings()
    {
        var now = Time.time;
        for (var i = WorldPings.Count - 1; i >= 0; i--)
        {
            if (WorldPings[i].ExpiresAt <= now)
            {
                WorldPings.RemoveAt(i);
            }
        }
    }

    private static string GetLocalPlayerName()
    {
        var player = PhotonNetwork.LocalPlayer;
        return player?.NickName ?? "local";
    }

    private static bool TryCreateWorldPing(Vector3 position, string pingType)
    {
        return TryCreateWorldPing(position, pingType, followViewId: 0, offsetY: 0);
    }

    private static bool TryCreateWorldPing(Vector3 position, string pingType, int followViewId, float offsetY)
    {
        var policy = new PingPolicy(true, _worldPingCooldown?.Value ?? 1f, _worldPingDuration?.Value ?? 6f, _worldPingRange?.Value ?? 80f);
        if (!policy.CanCreatePing(Time.time, _lastWorldPingTime))
        {
            return false;
        }

        _lastWorldPingTime = Time.time;
        CreateWorldPing(position, GetLocalPlayerName(), pingType, Time.time, policy.DurationSeconds, followViewId, offsetY);
        RaiseWorldPing(position, pingType, policy.DurationSeconds, followViewId, offsetY);
        return true;
    }

    private static bool TryGetPingTarget(out Vector3 position, out int followViewId, out float offsetY)
    {
        position = default;
        followViewId = 0;
        offsetY = 0;
        var camera = Camera.main;
        if (camera is null)
        {
            return false;
        }

        var range = Mathf.Max(0, _worldPingRange?.Value ?? 80f);
        var ray = new Ray(camera.transform.position, camera.transform.forward);
        if (Physics.Raycast(ray, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            position = hit.point;
            if (_followTargetedObjects?.Value == true)
            {
                var photonView = hit.collider.GetComponentInParent<PhotonView>();
                if (photonView is not null)
                {
                    followViewId = photonView.ViewID;
                    offsetY = Mathf.Max(0, _followMarkerOffsetY?.Value ?? 0.5f);
                }
            }

            return true;
        }

        position = ray.GetPoint(range);
        return true;
    }

    private static void ShowWheel()
    {
        _wheelVisible = true;
        _savedCursorLockMode = Cursor.lockState;
        _savedCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        UpdateWheelSelection();
    }

    private static void HideWheel()
    {
        if (!_wheelVisible)
        {
            return;
        }

        _wheelVisible = false;
        Cursor.lockState = _savedCursorLockMode;
        Cursor.visible = _savedCursorVisible;
    }

    private static void UpdateWheelSelection()
    {
        var mouse = Input.mousePosition;
        var selection = PingWheelSelection.GetSelectedIndex(
            mouse.x - _wheelCenter.x,
            mouse.y - _wheelCenter.y,
            _radialWheelDeadZone?.Value ?? 30f,
            PingTypes.Length);

        if (selection.HasValue)
        {
            _selectedPingTypeIndex = Mathf.Clamp(selection.Value, 0, PingTypes.Length - 1);
        }
    }

    private static void EnsureWheelGui()
    {
        _wheelBackgroundTexture ??= MakeTexture(new Color(0f, 0f, 0f, 0.58f));
        _wheelSectionTexture ??= MakeTexture(new Color(0.12f, 0.13f, 0.15f, 0.78f));
        _wheelSelectedTexture ??= MakeTexture(new Color(0.15f, 0.45f, 0.95f, 0.86f));
        _wheelLabelStyle ??= new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            normal = { textColor = Color.white }
        };
        _wheelSelectedLabelStyle ??= new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            normal = { textColor = Color.white }
        };
    }

    private static Texture2D MakeTexture(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private sealed class WorldPingMarker
    {
        private readonly WorldPingMarkerState _state;

        public WorldPingMarker(Vector3 position, string ownerName, string pingType, float expiresAt, int followViewId, float offsetY)
        {
            Position = position;
            OwnerName = ownerName;
            PingType = string.IsNullOrWhiteSpace(pingType) ? "PING" : pingType;
            ExpiresAt = expiresAt;
            _state = new WorldPingMarkerState(position.x, position.y, position.z, followViewId, offsetY);
        }

        public Vector3 Position { get; }

        public string OwnerName { get; }

        public string PingType { get; }

        public float ExpiresAt { get; }

        public Vector3 ResolvePosition()
        {
            var resolved = _state.ResolvePosition(ResolvePhotonViewPosition);
            return new Vector3(resolved.X, resolved.Y, resolved.Z);
        }

        private static (float X, float Y, float Z)? ResolvePhotonViewPosition(int viewId)
        {
            var photonView = PhotonView.Find(viewId);
            if (photonView is null)
            {
                return null;
            }

            var position = photonView.transform.position;
            return (position.x, position.y, position.z);
        }
    }
}
