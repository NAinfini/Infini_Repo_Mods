using System;

namespace REPOSuite.Core.Extraction;

public sealed class ExtractionControlPolicy
{
    public ExtractionControlPolicy(bool isEnabled, bool requireConfirmation, float confirmationWindowSeconds)
    {
        IsEnabled = isEnabled;
        RequireConfirmation = requireConfirmation;
        ConfirmationWindowSeconds = Math.Max(0, confirmationWindowSeconds);
    }

    public bool IsEnabled { get; }

    public bool RequireConfirmation { get; }

    public float ConfirmationWindowSeconds { get; }

    public ExtractionControlDecision Evaluate(float pressedAtSeconds, float? lastBlockedPressAtSeconds)
    {
        if (!IsEnabled || !RequireConfirmation)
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

    public ExtractionControlDecision EvaluateConfirmedButton(float pressedAtSeconds, float? confirmedAtSeconds)
    {
        if (!IsEnabled || !RequireConfirmation)
        {
            return new ExtractionControlDecision(allowActivation: true, blockedPressAtSeconds: null);
        }

        var allowed = confirmedAtSeconds.HasValue &&
            pressedAtSeconds - confirmedAtSeconds.Value <= ConfirmationWindowSeconds;

        return new ExtractionControlDecision(allowed, blockedPressAtSeconds: null);
    }
}
