using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Health;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace InfiniHealthRegen;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniHealthRegenPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.healthregen";
    public const string PluginName = "InfiniHealthRegen";
    public const string PluginVersion = "0.1.0";

    private static readonly ConditionalWeakTable<PlayerHealth, HealthRegenState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _healPerSecond;
    private static ConfigEntry<float>? _delayAfterDamageSeconds;
    private Harmony? _harmony;
    private static bool _loggedApplied;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniHealthRegen", "Enabled", true, "Enable passive health regeneration.");
        _healPerSecond = Config.Bind("InfiniHealthRegen", "HealPerSecond", 5f, new ConfigDescription("Health restored per second.", new AcceptableValueRange<float>(0f, 100f)));
        _delayAfterDamageSeconds = Config.Bind("InfiniHealthRegen", "DelayAfterDamageSeconds", 5f, new ConfigDescription("Seconds after taking damage before regeneration resumes.", new AcceptableValueRange<float>(0f, 60f)));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniHealthRegenPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Tick(PlayerHealth playerHealth, float deltaTimeSeconds)
    {
        if (playerHealth is null || _enabled is null || _healPerSecond is null || _delayAfterDamageSeconds is null)
        {
            return;
        }

        var state = States.GetOrCreateValue(playerHealth);
        var currentHealth = HealthRef(playerHealth);
        var maxHealth = MaxHealthRef(playerHealth);

        if (currentHealth < state.LastObservedHealth)
        {
            state.SecondsSinceDamage = 0;
            state.StoredFractionalHeal = 0;
        }
        else
        {
            state.SecondsSinceDamage += Mathf.Max(0, deltaTimeSeconds);
        }

        var policy = new HealthRegenPolicy(
            _enabled.Value,
            _healPerSecond.Value,
            _delayAfterDamageSeconds.Value,
            state.StoredFractionalHeal);
        var result = policy.Tick(currentHealth, maxHealth, Mathf.Max(0, deltaTimeSeconds), state.SecondsSinceDamage);

        state.StoredFractionalHeal = result.StoredFractionalHeal;
        if (result.HealAmount > 0)
        {
            playerHealth.Heal(result.HealAmount, effect: true);

            if (!_loggedApplied)
            {
                InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied healing successfully.");
                _loggedApplied = true;
            }
        }

        state.LastObservedHealth = HealthRef(playerHealth);
    }

    private static readonly AccessTools.FieldRef<PlayerHealth, int> HealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> MaxHealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("maxHealth");

    private sealed class HealthRegenState
    {
        public int LastObservedHealth { get; set; } = int.MaxValue;

        public float SecondsSinceDamage { get; set; }

        public float StoredFractionalHeal { get; set; }
    }
}
