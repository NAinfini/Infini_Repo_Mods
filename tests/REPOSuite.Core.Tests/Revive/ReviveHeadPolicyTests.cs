using REPOSuite.Core.Revive;
using Xunit;

namespace REPOSuite.Core.Tests.Revive;

public sealed class ReviveHeadPolicyTests
{
    [Fact]
    public void ShouldReviveReturnsFalseWhenDisabled()
    {
        var policy = new ReviveHeadPolicy(isEnabled: false, reviveInTruck: true, reviveInExtraction: true);

        Assert.False(policy.ShouldRevive(isInTruck: true, isInExtraction: true, hasRevived: false));
    }

    [Fact]
    public void ShouldReviveReturnsTrueWhenHeadIsInTruckAndTruckReviveIsEnabled()
    {
        var policy = new ReviveHeadPolicy(isEnabled: true, reviveInTruck: true, reviveInExtraction: false);

        Assert.True(policy.ShouldRevive(isInTruck: true, isInExtraction: false, hasRevived: false));
    }

    [Fact]
    public void ShouldReviveReturnsTrueWhenHeadIsInExtractionAndExtractionReviveIsEnabled()
    {
        var policy = new ReviveHeadPolicy(isEnabled: true, reviveInTruck: false, reviveInExtraction: true);

        Assert.True(policy.ShouldRevive(isInTruck: false, isInExtraction: true, hasRevived: false));
    }

    [Fact]
    public void ShouldReviveReturnsFalseAfterReviveHasTriggered()
    {
        var policy = new ReviveHeadPolicy(isEnabled: true, reviveInTruck: true, reviveInExtraction: true);

        Assert.False(policy.ShouldRevive(isInTruck: true, isInExtraction: true, hasRevived: true));
    }

    [Fact]
    public void ShouldReviveReturnsFalseWhenHeadIsInCart()
    {
        var policy = new ReviveHeadPolicy(isEnabled: true, reviveInTruck: true, reviveInExtraction: true);

        Assert.False(policy.ShouldRevive(isInTruck: true, isInExtraction: false, hasRevived: false, isInCart: true));
    }
}
