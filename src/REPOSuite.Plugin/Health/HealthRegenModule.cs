using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using HarmonyLib;
using REPOSuite.Core.Health;
using REPOSuite.Core.Logging;
using UnityEngine;

namespace REPOSuite.Plugin.Health;

internal sealed class HealthRegenModule
{
    private const string ModuleName = "HealthRegen";

    private static readonly AccessTools.FieldRef<PlayerHealth, int> HealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> MaxHealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("maxHealth");

    private readonly ConditionalWeakTable<PlayerHealth, HealthRegenState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<float> _healPerSecond;
    private readonly ConfigEntry<float> _delayAfterDamageSeconds;
    private bool _loggedEnabled;

    public HealthRegenModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Health Regen", "Enabled", true, "Enable passive health regeneration.");
        _healPerSecond = config.Bind("Health Regen", "HealPerSecond", 5f, "Health restored per second.");
        _delayAfterDamageSeconds = config.Bind("Health Regen", "DelayAfterDamageSeconds", 5f, "Seconds after taking damage before regeneration resumes.");
    }

    public static HealthRegenModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new HealthRegenModule(config, logger);
        logger.Info(ModuleName, "Health Regen module initialized.");
    }

    public void Tick(PlayerHealth playerHealth, float deltaTimeSeconds)
    {
        if (playerHealth is null)
        {
            return;
        }

        var state = _states.GetOrCreateValue(playerHealth);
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

        var result = policy.Tick(
            currentHealth,
            maxHealth,
            Mathf.Max(0, deltaTimeSeconds),
            state.SecondsSinceDamage);

        state.StoredFractionalHeal = result.StoredFractionalHeal;

        if (result.HealAmount > 0)
        {
            playerHealth.Heal(result.HealAmount, effect: true);

            if (!_loggedEnabled)
            {
                _logger.Info(ModuleName, "Health Regen applied healing successfully.");
                _loggedEnabled = true;
            }
        }

        state.LastObservedHealth = HealthRef(playerHealth);
    }

    private sealed class HealthRegenState
    {
        public int LastObservedHealth { get; set; } = int.MaxValue;

        public float SecondsSinceDamage { get; set; }

        public float StoredFractionalHeal { get; set; }
    }
}
