using REPOSuite.Core.Extraction;
using Xunit;

namespace REPOSuite.Core.Tests.Extraction;

public sealed class ExtractionControlPolicyTests
{
    [Fact]
    public void EvaluateAllowsActivationWhenDisabled()
    {
        var policy = new ExtractionControlPolicy(isEnabled: false, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.Evaluate(pressedAtSeconds: 10, lastBlockedPressAtSeconds: null);

        Assert.True(result.AllowActivation);
        Assert.Null(result.BlockedPressAtSeconds);
    }

    [Fact]
    public void EvaluateBlocksFirstPressWhenConfirmationIsRequired()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.Evaluate(pressedAtSeconds: 10, lastBlockedPressAtSeconds: null);

        Assert.False(result.AllowActivation);
        Assert.Equal(10, result.BlockedPressAtSeconds);
    }

    [Fact]
    public void EvaluateAllowsSecondPressInsideConfirmationWindow()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.Evaluate(pressedAtSeconds: 14.9f, lastBlockedPressAtSeconds: 10);

        Assert.True(result.AllowActivation);
        Assert.Null(result.BlockedPressAtSeconds);
    }

    [Fact]
    public void EvaluateBlocksAgainAfterConfirmationWindowExpires()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.Evaluate(pressedAtSeconds: 15.1f, lastBlockedPressAtSeconds: 10);

        Assert.False(result.AllowActivation);
        Assert.Equal(15.1f, result.BlockedPressAtSeconds);
    }

    [Fact]
    public void EvaluateAllowsActivationWhenSecondPressIsNotRequired()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: false, confirmationWindowSeconds: 5);

        var result = policy.Evaluate(pressedAtSeconds: 10, lastBlockedPressAtSeconds: null);

        Assert.True(result.AllowActivation);
        Assert.Null(result.BlockedPressAtSeconds);
    }

    [Fact]
    public void EvaluateConfirmedButtonAllowsActivationInsideWindow()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.EvaluateConfirmedButton(pressedAtSeconds: 14.9f, confirmedAtSeconds: 10);

        Assert.True(result.AllowActivation);
    }

    [Fact]
    public void EvaluateConfirmedButtonBlocksActivationOutsideWindow()
    {
        var policy = new ExtractionControlPolicy(isEnabled: true, requireConfirmation: true, confirmationWindowSeconds: 5);

        var result = policy.EvaluateConfirmedButton(pressedAtSeconds: 15.1f, confirmedAtSeconds: 10);

        Assert.False(result.AllowActivation);
    }
}
