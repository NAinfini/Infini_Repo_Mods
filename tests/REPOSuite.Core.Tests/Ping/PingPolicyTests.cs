using REPOSuite.Core.Ping;
using Xunit;

namespace REPOSuite.Core.Tests.Ping;

public sealed class PingPolicyTests
{
    [Fact]
    public void CanCreatePingAllowsFirstPing()
    {
        var policy = new PingPolicy(isEnabled: true, cooldownSeconds: 1, durationSeconds: 5, range: 100);

        Assert.True(policy.CanCreatePing(nowSeconds: 10, lastPingSeconds: null));
    }

    [Fact]
    public void CanCreatePingBlocksDuringCooldown()
    {
        var policy = new PingPolicy(isEnabled: true, cooldownSeconds: 1, durationSeconds: 5, range: 100);

        Assert.False(policy.CanCreatePing(nowSeconds: 10.5f, lastPingSeconds: 10));
    }

    [Fact]
    public void IsExpiredUsesConfiguredDuration()
    {
        var policy = new PingPolicy(isEnabled: true, cooldownSeconds: 1, durationSeconds: 5, range: 100);

        Assert.False(policy.IsExpired(createdAtSeconds: 10, nowSeconds: 14.9f));
        Assert.True(policy.IsExpired(createdAtSeconds: 10, nowSeconds: 15.1f));
    }

    [Fact]
    public void ResolveVisualUsesConfiguredValuesOnlyWhenEnabled()
    {
        var disabled = new PingPolicy(isEnabled: false, cooldownSeconds: 1, durationSeconds: 5, range: 100);
        var enabled = new PingPolicy(isEnabled: true, cooldownSeconds: 1, durationSeconds: 5, range: 100);

        var original = disabled.ResolveVisual(1f, 2f, 3f, 4f, 5f, 6f);
        var overridden = enabled.ResolveVisual(1f, 2f, 3f, 4f, 5f, 6f);

        Assert.Equal(1f, original.Amount);
        Assert.Equal(2f, original.Frequency);
        Assert.Equal(3f, original.Duration);
        Assert.Equal(4f, overridden.Amount);
        Assert.Equal(5f, overridden.Frequency);
        Assert.Equal(6f, overridden.Duration);
    }

    [Fact]
    public void ResolveVisualCanClampConfiguredValuesToSafeMaximums()
    {
        var enabled = new PingPolicy(isEnabled: true, cooldownSeconds: 1, durationSeconds: 5, range: 100);

        var visual = enabled.ResolveVisual(
            originalAmount: 1f,
            originalFrequency: 2f,
            originalDuration: 3f,
            configuredAmount: 20f,
            configuredFrequency: 40f,
            configuredDuration: 60f,
            maxAmount: 10f,
            maxFrequency: 25f,
            maxDuration: 15f);

        Assert.Equal(10f, visual.Amount);
        Assert.Equal(25f, visual.Frequency);
        Assert.Equal(15f, visual.Duration);
    }
}
