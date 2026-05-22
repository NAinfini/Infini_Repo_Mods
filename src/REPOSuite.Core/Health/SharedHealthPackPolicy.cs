using System;

namespace REPOSuite.Core.Health;

public enum SharedHealthPackMode
{
    PackAmount,
    Full,
    Split
}

public sealed class SharedHealthPackPolicy
{
    public SharedHealthPackPolicy(bool isEnabled, int healAmount)
        : this(isEnabled, healAmount, SharedHealthPackMode.PackAmount)
    {
    }

    public SharedHealthPackPolicy(bool isEnabled, int healAmount, SharedHealthPackMode mode)
    {
        IsEnabled = isEnabled;
        HealAmount = Math.Max(0, healAmount);
        Mode = mode;
    }

    public bool IsEnabled { get; }

    public int HealAmount { get; }

    public SharedHealthPackMode Mode { get; }

    public int CalculateHeal(int currentHealth, int maxHealth, bool isOriginalUser)
    {
        return CalculateHeal(currentHealth, maxHealth, isOriginalUser, eligibleTeammates: 1);
    }

    public int CalculateHeal(int currentHealth, int maxHealth, bool isOriginalUser, int eligibleTeammates)
    {
        if (!IsEnabled || isOriginalUser || currentHealth <= 0 || currentHealth >= maxHealth)
        {
            return 0;
        }

        var missingHealth = maxHealth - currentHealth;
        var healAmount = Mode switch
        {
            SharedHealthPackMode.Full => missingHealth,
            SharedHealthPackMode.Split => (int)Math.Ceiling(HealAmount / (double)Math.Max(1, eligibleTeammates)),
            _ => HealAmount
        };

        return Math.Min(Math.Max(0, healAmount), missingHealth);
    }
}
