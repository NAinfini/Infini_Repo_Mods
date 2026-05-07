using System;

namespace REPOSuite.Core.Health;

public sealed class SharedHealthPackPolicy
{
    public SharedHealthPackPolicy(bool isEnabled, int healAmount)
    {
        IsEnabled = isEnabled;
        HealAmount = Math.Max(0, healAmount);
    }

    public bool IsEnabled { get; }

    public int HealAmount { get; }

    public int CalculateHeal(int currentHealth, int maxHealth, bool isOriginalUser)
    {
        if (!IsEnabled || isOriginalUser || currentHealth <= 0 || currentHealth >= maxHealth)
        {
            return 0;
        }

        return Math.Min(HealAmount, maxHealth - currentHealth);
    }
}
