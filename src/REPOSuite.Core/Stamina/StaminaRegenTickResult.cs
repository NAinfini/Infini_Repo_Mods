namespace REPOSuite.Core.Stamina;

public readonly struct StaminaRegenTickResult
{
    public StaminaRegenTickResult(float stamina, float secondsSinceSprint)
    {
        Stamina = stamina;
        SecondsSinceSprint = secondsSinceSprint;
    }

    public float Stamina { get; }

    public float SecondsSinceSprint { get; }
}
