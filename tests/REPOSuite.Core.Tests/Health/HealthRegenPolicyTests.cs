using REPOSuite.Core.Health;
using Xunit;

namespace REPOSuite.Core.Tests.Health;

public sealed class HealthRegenPolicyTests
{
    [Fact]
    public void TickDoesNotHealWhenDisabled()
    {
        var policy = new HealthRegenPolicy(isEnabled: false, healPerSecond: 5, delayAfterDamageSeconds: 0);

        var result = policy.Tick(currentHealth: 50, maxHealth: 100, deltaTimeSeconds: 1, secondsSinceDamage: 10);

        Assert.Equal(0, result.HealAmount);
        Assert.Equal(0, result.StoredFractionalHeal);
    }

    [Fact]
    public void TickHealsWholeAmountAndStoresFraction()
    {
        var policy = new HealthRegenPolicy(isEnabled: true, healPerSecond: 2.5f, delayAfterDamageSeconds: 0);

        var result = policy.Tick(currentHealth: 50, maxHealth: 100, deltaTimeSeconds: 1, secondsSinceDamage: 10);

        Assert.Equal(2, result.HealAmount);
        Assert.Equal(0.5f, result.StoredFractionalHeal);
    }

    [Fact]
    public void TickCarriesStoredFractionIntoNextTick()
    {
        var policy = new HealthRegenPolicy(isEnabled: true, healPerSecond: 2.5f, delayAfterDamageSeconds: 0, storedFractionalHeal: 0.5f);

        var result = policy.Tick(currentHealth: 50, maxHealth: 100, deltaTimeSeconds: 1, secondsSinceDamage: 10);

        Assert.Equal(3, result.HealAmount);
        Assert.Equal(0, result.StoredFractionalHeal);
    }

    [Fact]
    public void TickDoesNotHealPastMaxHealth()
    {
        var policy = new HealthRegenPolicy(isEnabled: true, healPerSecond: 10, delayAfterDamageSeconds: 0);

        var result = policy.Tick(currentHealth: 96, maxHealth: 100, deltaTimeSeconds: 1, secondsSinceDamage: 10);

        Assert.Equal(4, result.HealAmount);
        Assert.Equal(0, result.StoredFractionalHeal);
    }

    [Fact]
    public void TickWaitsForDamageDelay()
    {
        var policy = new HealthRegenPolicy(isEnabled: true, healPerSecond: 10, delayAfterDamageSeconds: 5);

        var result = policy.Tick(currentHealth: 50, maxHealth: 100, deltaTimeSeconds: 1, secondsSinceDamage: 3);

        Assert.Equal(0, result.HealAmount);
        Assert.Equal(0, result.StoredFractionalHeal);
    }
}
