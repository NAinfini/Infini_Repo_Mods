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
}
