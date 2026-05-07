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

    [Fact]
    public void BuildLobbyCountTextShowsResolvedCapacity()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.Equal("7 / 12", policy.BuildLobbyCountText(currentPlayers: 7, originalMaxPlayers: 6));
    }

    [Fact]
    public void BuildLobbyCountTextClampsCurrentPlayerCount()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.Equal("0 / 12", policy.BuildLobbyCountText(currentPlayers: -3, originalMaxPlayers: 6));
    }

    [Theory]
    [InlineData("Test Room", "7 / 12", "Test Room (7 / 12)")]
    [InlineData("Test Room (6 / 12)", "7 / 12", "Test Room (7 / 12)")]
    [InlineData("Test Room (Public)", "7 / 12", "Test Room (Public) (7 / 12)")]
    public void BuildLobbyRoomNameWithCountReplacesOnlyManagedCountSuffix(string roomName, string countText, string expected)
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.Equal(expected, policy.BuildLobbyRoomNameWithCount(roomName, countText));
    }
}
