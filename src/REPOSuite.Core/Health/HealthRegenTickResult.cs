namespace REPOSuite.Core.Health;

public readonly struct HealthRegenTickResult
{
    public HealthRegenTickResult(int healAmount, float storedFractionalHeal)
    {
        HealAmount = healAmount;
        StoredFractionalHeal = storedFractionalHeal;
    }

    public int HealAmount { get; }

    public float StoredFractionalHeal { get; }
}
