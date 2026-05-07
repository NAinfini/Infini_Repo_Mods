using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Stamina;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace InfiniStaminaRegen;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniStaminaRegenPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.staminaregen";
    public const string PluginName = "InfiniStaminaRegen";
    public const string PluginVersion = "0.1.0";

    private static readonly ConditionalWeakTable<PlayerController, StaminaRegenState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _regenPerSecond;
    private static ConfigEntry<float>? _delayAfterSprintSeconds;
    private Harmony? _harmony;
    private static bool _loggedApplied;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniStaminaRegen", "Enabled", true, "Enable passive stamina regeneration.");
        _regenPerSecond = Config.Bind("InfiniStaminaRegen", "RegenPerSecond", 10f, new ConfigDescription("Stamina restored per second.", new AcceptableValueRange<float>(0f, 100f)));
        _delayAfterSprintSeconds = Config.Bind("InfiniStaminaRegen", "DelayAfterSprintSeconds", 1f, new ConfigDescription("Seconds after sprinting before regeneration resumes.", new AcceptableValueRange<float>(0f, 60f)));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniStaminaRegenPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Tick(PlayerController playerController, float deltaTimeSeconds)
    {
        if (playerController is null || _enabled is null || _regenPerSecond is null || _delayAfterSprintSeconds is null)
        {
            return;
        }

        var state = States.GetOrCreateValue(playerController);
        var policy = new StaminaRegenPolicy(_enabled.Value, _regenPerSecond.Value, _delayAfterSprintSeconds.Value);
        var currentStamina = playerController.EnergyCurrent;
        var result = policy.Tick(
            currentStamina,
            playerController.EnergyStart,
            playerController.sprinting,
            Mathf.Max(0, deltaTimeSeconds),
            state.SecondsSinceSprint);

        state.SecondsSinceSprint = result.SecondsSinceSprint;
        playerController.EnergyCurrent = result.Stamina;

        if (!_loggedApplied && result.Stamina > currentStamina)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied stamina successfully.");
            _loggedApplied = true;
        }
    }

    private sealed class StaminaRegenState
    {
        public float SecondsSinceSprint { get; set; }
    }
}
