using System;

namespace REPOSuite.Core.Stamina;

public sealed class StaminaRegenPolicy
{
    public StaminaRegenPolicy(bool isEnabled, float regenPerSecond, float delayAfterSprintSeconds)
        : this(isEnabled, regenPerSecond, delayAfterSprintSeconds, rampMaxMultiplier: 1, rampSeconds: 0)
    {
    }

    public StaminaRegenPolicy(
        bool isEnabled,
        float regenPerSecond,
        float delayAfterSprintSeconds,
        float rampMaxMultiplier,
        float rampSeconds)
    {
        IsEnabled = isEnabled;
        RegenPerSecond = Math.Max(0, regenPerSecond);
        DelayAfterSprintSeconds = Math.Max(0, delayAfterSprintSeconds);
        RampMaxMultiplier = Math.Max(1, rampMaxMultiplier);
        RampSeconds = Math.Max(0, rampSeconds);
    }

    public bool IsEnabled { get; }

    public float RegenPerSecond { get; }

    public float DelayAfterSprintSeconds { get; }

    public float RampMaxMultiplier { get; }

    public float RampSeconds { get; }

    public StaminaRegenTickResult Tick(
        float currentStamina,
        float maxStamina,
        bool isSprinting,
        float deltaTimeSeconds,
        float secondsSinceSprint)
    {
        var safeMaxStamina = NormalizeNonNegative(maxStamina);
        var safeCurrentStamina = Math.Min(NormalizeNonNegative(currentStamina), safeMaxStamina);

        if (!IsEnabled)
        {
            return new StaminaRegenTickResult(safeCurrentStamina, secondsSinceSprint);
        }

        if (isSprinting)
        {
            return new StaminaRegenTickResult(safeCurrentStamina, 0);
        }

        var nextSecondsSinceSprint = secondsSinceSprint + Math.Max(0, deltaTimeSeconds);
        if (nextSecondsSinceSprint <= DelayAfterSprintSeconds)
        {
            return new StaminaRegenTickResult(safeCurrentStamina, nextSecondsSinceSprint);
        }

        var activeSeconds = Math.Max(0, nextSecondsSinceSprint - DelayAfterSprintSeconds);
        var rampProgress = RampSeconds <= 0 ? 1 : Math.Min(1, activeSeconds / RampSeconds);
        var multiplier = 1 + ((RampMaxMultiplier - 1) * rampProgress);
        var nextStamina = Math.Min(safeMaxStamina, safeCurrentStamina + RegenPerSecond * multiplier * Math.Max(0, deltaTimeSeconds));
        return new StaminaRegenTickResult(nextStamina, nextSecondsSinceSprint);
    }

    private static float NormalizeNonNegative(float value)
    {
        return value > 0 && !float.IsNaN(value) && !float.IsInfinity(value) ? value : 0;
    }
}
