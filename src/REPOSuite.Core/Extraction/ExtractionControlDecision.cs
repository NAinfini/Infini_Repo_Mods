namespace REPOSuite.Core.Extraction;

public sealed class ExtractionControlDecision
{
    public ExtractionControlDecision(bool allowActivation, float? blockedPressAtSeconds)
    {
        AllowActivation = allowActivation;
        BlockedPressAtSeconds = blockedPressAtSeconds;
    }

    public bool AllowActivation { get; }

    public float? BlockedPressAtSeconds { get; }
}
