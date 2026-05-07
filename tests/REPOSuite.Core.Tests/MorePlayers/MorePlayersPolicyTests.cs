using REPOSuite.Core.MorePlayers;
using Xunit;

namespace REPOSuite.Core.Tests.MorePlayers;

public sealed class MorePlayersPolicyTests
{
    [Fact]
    public void ResolveMaxPlayersReturnsOriginalWhenDisabled()
    {
        var policy = new MorePlayersPolicy(isEnabled: false, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.Equal(6, policy.ResolveMaxPlayers(originalMaxPlayers: 6));
    }

    [Fact]
    public void ResolveMaxPlayersClampsConfiguredValueToHardLimit()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 32, hardLimit: 16);

        Assert.Equal(16, policy.ResolveMaxPlayers(originalMaxPlayers: 6));
    }

    [Fact]
    public void RequiresAllPlayersMessageMentionsConfiguredCap()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.Contains("12", policy.BuildCompatibilityMessage(), System.StringComparison.Ordinal);
    }
}
