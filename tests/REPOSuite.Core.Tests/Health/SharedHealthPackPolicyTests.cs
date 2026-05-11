using REPOSuite.Core.Health;
using Xunit;

namespace REPOSuite.Core.Tests.Health;

public sealed class SharedHealthPackPolicyTests
{
    [Fact]
    public void CalculateHealReturnsZeroWhenDisabled()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: false, healAmount: 25);

        var heal = policy.CalculateHeal(currentHealth: 50, maxHealth: 100, isOriginalUser: false);

        Assert.Equal(0, heal);
    }

    [Fact]
    public void CalculateHealSkipsOriginalUser()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: true, healAmount: 25);

        var heal = policy.CalculateHeal(currentHealth: 50, maxHealth: 100, isOriginalUser: true);

        Assert.Equal(0, heal);
    }

    [Fact]
    public void CalculateHealCapsAtMaxHealth()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: true, healAmount: 25);

        var heal = policy.CalculateHeal(currentHealth: 90, maxHealth: 100, isOriginalUser: false);

        Assert.Equal(10, heal);
    }

    [Fact]
    public void CalculateHealCanFullyHealTeammates()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: true, healAmount: 25, mode: SharedHealthPackMode.Full);

        var heal = policy.CalculateHeal(currentHealth: 40, maxHealth: 100, isOriginalUser: false, eligibleTeammates: 3);

        Assert.Equal(60, heal);
    }

    [Fact]
    public void CalculateHealCanSplitPackAmountAcrossEligibleTeammates()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: true, healAmount: 25, mode: SharedHealthPackMode.Split);

        var heal = policy.CalculateHeal(currentHealth: 40, maxHealth: 100, isOriginalUser: false, eligibleTeammates: 3);

        Assert.Equal(9, heal);
    }

    [Fact]
    public void CalculateHealSplitModeUsesAtLeastOneRecipient()
    {
        var policy = new SharedHealthPackPolicy(isEnabled: true, healAmount: 25, mode: SharedHealthPackMode.Split);

        var heal = policy.CalculateHeal(currentHealth: 40, maxHealth: 100, isOriginalUser: false, eligibleTeammates: 0);

        Assert.Equal(25, heal);
    }
}
