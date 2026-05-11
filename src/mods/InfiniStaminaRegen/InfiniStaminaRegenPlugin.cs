using System;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using UnityEngine;

namespace InfiniStaminaRegen;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniStaminaRegenPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.staminaregen";
    public const string PluginName = "InfiniStaminaRegen";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static readonly ConditionalWeakTable<PlayerController, RegenState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _regenPerSecond;
    private static ConfigEntry<float>? _delayAfterSprint;
    private static ConfigEntry<float>? _rampMax;
    private static ConfigEntry<float>? _rampSeconds;

    private static readonly AccessTools.FieldRef<PlayerAvatar, bool>? DeadSetRef =
        SafeAccessTools.SafeFieldRef<PlayerAvatar, bool>("deadSet");

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("StaminaRegen", "Enabled", true, "Enable passive stamina regeneration.");
        _regenPerSecond = Config.Bind("StaminaRegen", "RegenPerSecond", 3f,
            new ConfigDescription("Stamina restored per second.", new AcceptableValueRange<float>(0f, 100f)));
        _delayAfterSprint = Config.Bind("StaminaRegen", "DelayAfterSprint", 1f,
            new ConfigDescription("Seconds after sprinting before regen starts.", new AcceptableValueRange<float>(0f, 60f)));
        _rampMax = Config.Bind("StaminaRegen", "RampMaxMultiplier", 1.5f,
            new ConfigDescription("Max regen multiplier after ramp completes.", new AcceptableValueRange<float>(1f, 5f)));
        _rampSeconds = Config.Bind("StaminaRegen", "RampSeconds", 3f,
            new ConfigDescription("Seconds to reach max regen multiplier.", new AcceptableValueRange<float>(0f, 30f)));

        Log.Config("Enabled", _enabled.Value);
        Log.Config("RegenPerSecond", _regenPerSecond.Value);
        Log.Config("DelayAfterSprint", _delayAfterSprint.Value);

        new Harmony(PluginGuid).PatchAll(typeof(InfiniStaminaRegenPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void Tick(PlayerController controller, float dt)
    {
        if (controller == null) return;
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

        var isLocal = ReferenceEquals(PlayerController.instance, controller);
        if (PhotonNetwork.InRoom && !isLocal) return;

        if (DeadSetRef != null && PlayerAvatar.instance != null && DeadSetRef(PlayerAvatar.instance)) return;

        var state = States.GetOrCreateValue(controller);
        var current = controller.EnergyCurrent;
        var max = controller.EnergyStart;
        if (max <= 0f) return;

        var clampedDt = Math.Min(dt, 0.25f);

        if (controller.sprinting)
        {
            state.TimeSinceSprint = 0f;
            return;
        }

        state.TimeSinceSprint += clampedDt;
        if (state.TimeSinceSprint < _delayAfterSprint!.Value) return;
        if (current >= max) return;

        var rampTime = state.TimeSinceSprint - _delayAfterSprint.Value;
        var rampDuration = Math.Max(0.01f, _rampSeconds!.Value);
        var rampFactor = 1f + (_rampMax!.Value - 1f) * Mathf.Clamp01(rampTime / rampDuration);

        var regen = _regenPerSecond!.Value * rampFactor * clampedDt;
        controller.EnergyCurrent = Mathf.Min(max, current + regen);
    }

    private sealed class RegenState
    {
        public float TimeSinceSprint;
    }
}

[HarmonyPatch(typeof(PlayerController), "Start")]
internal static class PlayerControllerStartPatch
{
    private static void Postfix(PlayerController __instance)
    {
        try
        {
            if (__instance == null) return;
            if (__instance.GetComponent<StaminaRegenBehaviour>() != null) return;
            var behaviour = __instance.gameObject.AddComponent<StaminaRegenBehaviour>();
            behaviour.PlayerController = __instance;
        }
        catch (Exception ex)
        {
            InfiniStaminaRegenPlugin.Log.Error("PlayerController.Start patch failed", ex);
        }
    }
}
