namespace REPOSuite.Core.Ping;

public sealed class PingVisualSettings
{
    public PingVisualSettings(float amount, float frequency, float duration)
    {
        Amount = amount;
        Frequency = frequency;
        Duration = duration;
    }

    public float Amount { get; }

    public float Frequency { get; }

    public float Duration { get; }
}
