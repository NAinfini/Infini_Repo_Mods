using REPOSuite.Core.Stamina;
using Xunit;

namespace REPOSuite.Core.Tests.Stamina;

public sealed class StaminaRegenPolicyTests
{
    [Fact]
    public void TickDoesNotRegenWhenDisabled()
    {
        var policy = new StaminaRegenPolicy(isEnabled: false, regenPerSecond: 10, delayAfterSprintSeconds: 0);

        var result = policy.Tick(currentStamina: 50, maxStamina: 100, isSprinting: false, deltaTimeSeconds: 1, secondsSinceSprint: 10);

        Assert.Equal(50, result.Stamina);
        Assert.Equal(10, result.SecondsSinceSprint);
    }

    [Fact]
    public void TickRegensStaminaWithoutPassingMax()
    {
        var policy = new StaminaRegenPolicy(isEnabled: true, regenPerSecond: 20, delayAfterSprintSeconds: 0);

        var result = policy.Tick(currentStamina: 90, maxStamina: 100, isSprinting: false, deltaTimeSeconds: 1, secondsSinceSprint: 10);

        Assert.Equal(100, result.Stamina);
    }

    [Fact]
    public void TickWaitsForSprintDelay()
    {
        var policy = new StaminaRegenPolicy(isEnabled: true, regenPerSecond: 20, delayAfterSprintSeconds: 3);

        var result = policy.Tick(currentStamina: 50, maxStamina: 100, isSprinting: false, deltaTimeSeconds: 1, secondsSinceSprint: 2);

        Assert.Equal(50, result.Stamina);
        Assert.Equal(3, result.SecondsSinceSprint);
    }

    [Fact]
    public void TickResetsDelayWhileSprinting()
    {
        var policy = new StaminaRegenPolicy(isEnabled: true, regenPerSecond: 20, delayAfterSprintSeconds: 0);

        var result = policy.Tick(currentStamina: 50, maxStamina: 100, isSprinting: true, deltaTimeSeconds: 1, secondsSinceSprint: 10);

        Assert.Equal(50, result.Stamina);
        Assert.Equal(0, result.SecondsSinceSprint);
    }
}
