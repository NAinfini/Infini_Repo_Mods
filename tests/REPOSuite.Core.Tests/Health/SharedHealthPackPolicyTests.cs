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
}
