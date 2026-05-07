using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Stamina;
using UnityEngine;

namespace REPOSuite.Plugin.Stamina;

internal sealed class StaminaRegenModule
{
    private const string ModuleName = "StaminaRegen";

    private readonly ConditionalWeakTable<PlayerController, StaminaRegenState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<float> _regenPerSecond;
    private readonly ConfigEntry<float> _delayAfterSprintSeconds;
    private bool _loggedEnabled;

    public StaminaRegenModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Stamina Regen", "Enabled", true, "Enable passive stamina regeneration.");
        _regenPerSecond = config.Bind("Stamina Regen", "RegenPerSecond", 10f, "Stamina restored per second.");
        _delayAfterSprintSeconds = config.Bind("Stamina Regen", "DelayAfterSprintSeconds", 1f, "Seconds after sprinting before regeneration resumes.");
    }

    public static StaminaRegenModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new StaminaRegenModule(config, logger);
        logger.Info(ModuleName, "Stamina Regen module initialized.");
    }

    public void Tick(PlayerController playerController, float deltaTimeSeconds)
    {
        if (playerController is null)
        {
            return;
        }

        var state = _states.GetOrCreateValue(playerController);
        var policy = new StaminaRegenPolicy(
            _enabled.Value,
            _regenPerSecond.Value,
            _delayAfterSprintSeconds.Value);

        var currentStamina = playerController.EnergyCurrent;
        var result = policy.Tick(
            currentStamina,
            playerController.EnergyStart,
            playerController.sprinting,
            Mathf.Max(0, deltaTimeSeconds),
            state.SecondsSinceSprint);

        state.SecondsSinceSprint = result.SecondsSinceSprint;
        playerController.EnergyCurrent = result.Stamina;

        if (!_loggedEnabled && result.Stamina > currentStamina)
        {
            _logger.Info(ModuleName, "Stamina Regen applied stamina successfully.");
            _loggedEnabled = true;
        }
    }

    private sealed class StaminaRegenState
    {
        public float SecondsSinceSprint { get; set; }
    }
}
