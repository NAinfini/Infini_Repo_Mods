using System;

namespace REPOSuite.Core.Extraction;

public sealed class ExtractionControlPolicy
{
    public ExtractionControlPolicy(bool isEnabled, bool requireSecondPress, float confirmationWindowSeconds)
    {
        IsEnabled = isEnabled;
        RequireSecondPress = requireSecondPress;
        ConfirmationWindowSeconds = Math.Max(0, confirmationWindowSeconds);
    }

    public bool IsEnabled { get; }

    public bool RequireSecondPress { get; }

    public float ConfirmationWindowSeconds { get; }

    public ExtractionControlDecision Evaluate(float pressedAtSeconds, float? lastBlockedPressAtSeconds)
    {
        if (!IsEnabled || !RequireSecondPress)
        {
            return new ExtractionControlDecision(allowActivation: true, blockedPressAtSeconds: null);
        }

        if (lastBlockedPressAtSeconds.HasValue &&
            pressedAtSeconds - lastBlockedPressAtSeconds.Value <= ConfirmationWindowSeconds)
        {
            return new ExtractionControlDecision(allowActivation: true, blockedPressAtSeconds: null);
        }

        return new ExtractionControlDecision(allowActivation: false, blockedPressAtSeconds: pressedAtSeconds);
    }
}
