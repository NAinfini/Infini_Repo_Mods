using System;

namespace REPOSuite.Core.Stamina;

public sealed class StaminaRegenPolicy
{
    public StaminaRegenPolicy(bool isEnabled, float regenPerSecond, float delayAfterSprintSeconds)
    {
        IsEnabled = isEnabled;
        RegenPerSecond = Math.Max(0, regenPerSecond);
        DelayAfterSprintSeconds = Math.Max(0, delayAfterSprintSeconds);
    }

    public bool IsEnabled { get; }

    public float RegenPerSecond { get; }

    public float DelayAfterSprintSeconds { get; }

    public StaminaRegenTickResult Tick(
        float currentStamina,
        float maxStamina,
        bool isSprinting,
        float deltaTimeSeconds,
        float secondsSinceSprint)
    {
        if (!IsEnabled)
        {
            return new StaminaRegenTickResult(currentStamina, secondsSinceSprint);
        }

        if (isSprinting)
        {
            return new StaminaRegenTickResult(currentStamina, 0);
        }

        var nextSecondsSinceSprint = secondsSinceSprint + Math.Max(0, deltaTimeSeconds);
        if (nextSecondsSinceSprint <= DelayAfterSprintSeconds)
        {
            return new StaminaRegenTickResult(currentStamina, nextSecondsSinceSprint);
        }

        var nextStamina = Math.Min(maxStamina, currentStamina + RegenPerSecond * Math.Max(0, deltaTimeSeconds));
        return new StaminaRegenTickResult(nextStamina, nextSecondsSinceSprint);
    }
}
