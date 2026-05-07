using System;

namespace REPOSuite.Core.Health;

public sealed class HealthRegenPolicy
{
    public HealthRegenPolicy(
        bool isEnabled,
        float healPerSecond,
        float delayAfterDamageSeconds,
        float storedFractionalHeal = 0)
    {
        IsEnabled = isEnabled;
        HealPerSecond = Math.Max(0, healPerSecond);
        DelayAfterDamageSeconds = Math.Max(0, delayAfterDamageSeconds);
        StoredFractionalHeal = Math.Max(0, storedFractionalHeal);
    }

    public bool IsEnabled { get; }

    public float HealPerSecond { get; }

    public float DelayAfterDamageSeconds { get; }

    public float StoredFractionalHeal { get; }

    public HealthRegenTickResult Tick(
        int currentHealth,
        int maxHealth,
        float deltaTimeSeconds,
        float secondsSinceDamage)
    {
        if (!IsEnabled || currentHealth <= 0 || currentHealth >= maxHealth || secondsSinceDamage < DelayAfterDamageSeconds)
        {
            return new HealthRegenTickResult(0, 0);
        }

        var rawHeal = StoredFractionalHeal + HealPerSecond * Math.Max(0, deltaTimeSeconds);
        var wholeHeal = (int)Math.Floor(rawHeal);

        if (wholeHeal <= 0)
        {
            return new HealthRegenTickResult(0, rawHeal);
        }

        var cappedHeal = Math.Min(wholeHeal, maxHealth - currentHealth);
        var remainingFraction = cappedHeal == wholeHeal ? rawHeal - wholeHeal : 0;

        return new HealthRegenTickResult(cappedHeal, remainingFraction);
    }
}
