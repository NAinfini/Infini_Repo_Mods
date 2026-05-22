using System;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using UnityEngine;

namespace InfiniHealthRegen;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniHealthRegenPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.healthregen";
    public const string PluginName = "InfiniHealthRegen";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static readonly ConditionalWeakTable<PlayerHealth, RegenState> States = new();

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _healPerSecond;
    private static ConfigEntry<float>? _delayAfterDamage;

    private static readonly AccessTools.FieldRef<PlayerHealth, int>? HealthRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int>? MaxHealthRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, int>("maxHealth");

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar>? PlayerAvatarRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<PlayerAvatar, bool>? DeadSetRef =
        SafeAccessTools.SafeFieldRef<PlayerAvatar, bool>("deadSet");

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("HealthRegen", "Enabled", true, "Enable passive health regeneration.");
        _healPerSecond = Config.Bind("HealthRegen", "HealPerSecond", 1f,
            new ConfigDescription("Health restored per second.", new AcceptableValueRange<float>(0f, 100f)));
        _delayAfterDamage = Config.Bind("HealthRegen", "DelayAfterDamage", 5f,
            new ConfigDescription("Seconds after damage before regen resumes.", new AcceptableValueRange<float>(0f, 60f)));

        Log.Config("Enabled", _enabled.Value);
        Log.Config("HealPerSecond", _healPerSecond.Value);
        Log.Config("DelayAfterDamage", _delayAfterDamage.Value);

        if (HealthRef == null || MaxHealthRef == null)
        {
            Log.Error("One or more field references failed to resolve — mod will not function");
            return;
        }

        new Harmony(PluginGuid).PatchAll(typeof(InfiniHealthRegenPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void Tick(PlayerHealth playerHealth, float dt)
    {
        if (playerHealth == null) return;
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("tick_disabled", "Tick skipped — mod disabled");
            return;
        }
        if (!GameState.IsInLevel() && !GameState.IsInArena() && !GameState.IsInShop())
        {
            Log.DebugOnce("tick_wrong_scene", "Tick skipped — not in level/arena/shop");
            return;
        }
        if (HealthRef == null || MaxHealthRef == null) return;

        if (!IsLocalPlayer(playerHealth)) return;

        if (DeadSetRef != null && PlayerAvatarRef != null)
        {
            var avatar = PlayerAvatarRef(playerHealth);
            if (avatar != null && DeadSetRef(avatar)) return;
        }

        var state = States.GetOrCreateValue(playerHealth);
        var health = HealthRef(playerHealth);
        var maxHealth = MaxHealthRef(playerHealth);

        var clampedDt = Math.Min(dt, 0.25f);

        if (health < state.LastHealth && state.LastHealth >= 0)
        {
            state.TimeSinceDamage = 0f;
            state.FractionalHeal = 0f;
            Log.Debug($"Damage detected: health {state.LastHealth} -> {health}");
        }
        else if (state.LastHealth >= 0)
        {
            state.TimeSinceDamage += clampedDt;
        }

        state.LastHealth = health;

        if (health <= 0 || health >= maxHealth) return;
        if (state.TimeSinceDamage < _delayAfterDamage!.Value) return;

        state.FractionalHeal += _healPerSecond!.Value * clampedDt;
        var wholeHeal = (int)state.FractionalHeal;
        if (wholeHeal <= 0) return;

        var capped = Math.Min(wholeHeal, maxHealth - health);
        state.FractionalHeal -= capped;
        var newHealth = health + capped;

        HealthRef!(playerHealth) = newHealth;
        state.LastHealth = newHealth;
    }

    private static bool IsLocalPlayer(PlayerHealth playerHealth)
    {
        if (PlayerAvatarRef == null) return true;
        var avatar = PlayerAvatarRef(playerHealth);
        if (avatar == null) return true;
        var pv = avatar.GetComponentInParent<PhotonView>() ?? avatar.GetComponent<PhotonView>();
        return pv == null || pv.IsMine;
    }

    private sealed class RegenState
    {
        public int LastHealth = -1;
        public float TimeSinceDamage;
        public float FractionalHeal;
    }
}
