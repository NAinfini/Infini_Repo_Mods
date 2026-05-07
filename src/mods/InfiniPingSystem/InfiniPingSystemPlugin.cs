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
    private static ConfigEntry<KeyboardShortcut>? _pingTypeNextKey;
    private static ConfigEntry<float>? _worldPingRange;
    private static ConfigEntry<float>? _worldPingCooldown;
    private static ConfigEntry<float>? _worldPingDuration;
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
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniPingSystem", "Enabled", true, "Enable Ping Plus for built-in item pings.");
        _worldPingEnabled = Config.Bind("InfiniPingSystem", "WorldPingEnabled", true, "Enable networked world pings using a raycast from the local camera.");
        _worldPingKey = Config.Bind("InfiniPingSystem", "WorldPingKey", new KeyboardShortcut(KeyCode.Mouse2), "Key used for custom world pings.");
        _pingTypeNextKey = Config.Bind("InfiniPingSystem", "PingTypeNextKey", new KeyboardShortcut(KeyCode.Mouse2, KeyCode.LeftShift), "Cycle custom ping type.");
        _worldPingRange = Config.Bind("InfiniPingSystem", "WorldPingRange", 80f, "Maximum raycast distance for custom world pings.");
        _worldPingCooldown = Config.Bind("InfiniPingSystem", "WorldPingCooldown", 1f, "Cooldown between custom world pings.");
        _worldPingDuration = Config.Bind("InfiniPingSystem", "WorldPingDuration", 6f, "How long custom world pings remain visible.");
        _pingAmount = Config.Bind("InfiniPingSystem", "ItemPingAmount", 1.35f, "Visual amount for built-in item pings.");
        _pingFrequency = Config.Bind("InfiniPingSystem", "ItemPingFrequency", 10f, "Visual frequency for built-in item pings.");
        _pingDuration = Config.Bind("InfiniPingSystem", "ItemPingDuration", 1.5f, "Visual duration for built-in item pings.");
        _maxPingAmount = Config.Bind("InfiniPingSystem", "MaxItemPingAmount", 10f, "Safety cap for item ping visual amount.");
        _maxPingFrequency = Config.Bind("InfiniPingSystem", "MaxItemPingFrequency", 25f, "Safety cap for item ping visual frequency.");
        _maxPingDuration = Config.Bind("InfiniPingSystem", "MaxItemPingDuration", 15f, "Safety cap for item ping visual duration.");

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

        if (_enabled?.Value == true && _worldPingEnabled?.Value == true && _pingTypeNextKey?.Value.IsDown() == true)
        {
            _selectedPingTypeIndex = (_selectedPingTypeIndex + 1) % PingTypes.Length;
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Selected world ping type: {PingTypes[_selectedPingTypeIndex]}.");
            return;
        }

        if (_enabled?.Value != true || _worldPingEnabled?.Value != true || _worldPingKey?.Value.IsDown() != true)
        {
            return;
        }

        var policy = new PingPolicy(true, _worldPingCooldown?.Value ?? 1f, _worldPingDuration?.Value ?? 6f, _worldPingRange?.Value ?? 80f);
        if (!policy.CanCreatePing(Time.time, _lastWorldPingTime))
        {
            return;
        }

        var camera = Camera.main;
        if (camera is null)
        {
            return;
        }

        var ray = new Ray(camera.transform.position, camera.transform.forward);
        var position = Physics.Raycast(ray, out var hit, policy.Range) ? hit.point : ray.GetPoint(policy.Range);
        _lastWorldPingTime = Time.time;
        var pingType = PingTypes[_selectedPingTypeIndex];
        CreateWorldPing(position, GetLocalPlayerName(), pingType, Time.time, policy.DurationSeconds);
        RaiseWorldPing(position, pingType, policy.DurationSeconds);
    }

    private void OnGUI()
    {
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

            var screen = camera.WorldToScreenPoint(ping.Position);
            if (screen.z <= 0)
            {
                continue;
            }

            var label = string.IsNullOrWhiteSpace(ping.OwnerName) ? ping.PingType : $"{ping.PingType} {ping.OwnerName}";
            var rect = new Rect(screen.x - 60f, Screen.height - screen.y - 12f, 120f, 24f);
            GUI.Label(rect, label);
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
        CreateWorldPing(position, owner, pingType, Time.time, duration);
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
        if (!PhotonNetwork.InRoom)
        {
            return;
        }

        var data = new object[] { position.x, position.y, position.z, duration, GetLocalPlayerName(), pingType };
        PhotonNetwork.RaiseEvent(
            WorldPingEventCode,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable);
    }

    private static void CreateWorldPing(Vector3 position, string ownerName, string pingType, float now, float duration)
    {
        WorldPings.Add(new WorldPingMarker(position, ownerName, pingType, now + Mathf.Max(0.1f, duration)));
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

    private sealed class WorldPingMarker
    {
        public WorldPingMarker(Vector3 position, string ownerName, string pingType, float expiresAt)
        {
            Position = position;
            OwnerName = ownerName;
            PingType = string.IsNullOrWhiteSpace(pingType) ? "PING" : pingType;
            ExpiresAt = expiresAt;
        }

        public Vector3 Position { get; }

        public string OwnerName { get; }

        public string PingType { get; }

        public float ExpiresAt { get; }
    }
}
