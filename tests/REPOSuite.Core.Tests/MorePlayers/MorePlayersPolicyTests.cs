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

    [Fact]
    public void ShouldUseNativeSetMaxPlayersWhenEnabledAndResolvedCapDiffers()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.True(policy.ShouldUseNativeSetMaxPlayers(currentMaxPlayers: 6, originalMaxPlayers: 6));
    }

    [Fact]
    public void ShouldUseNativeSetMaxPlayersReturnsFalseWhenDisabled()
    {
        var policy = new MorePlayersPolicy(isEnabled: false, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.False(policy.ShouldUseNativeSetMaxPlayers(currentMaxPlayers: 6, originalMaxPlayers: 6));
    }

    [Fact]
    public void ShouldUseNativeSetMaxPlayersReturnsFalseWhenCapAlreadyResolved()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.False(policy.ShouldUseNativeSetMaxPlayers(currentMaxPlayers: 12, originalMaxPlayers: 6));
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

    [Theory]
    [InlineData("Menu Button - Private Game", "Private Game", "Menu Page Main(Clone)")]
    [InlineData("Menu Button - Public Game", "Public Game", "Menu Page Main(Clone)")]
    public void ShouldInvokeLobbyConfirmationDirectlyReturnsFalseForMainLobbyButtons(string buttonName, string buttonText, string menuPageName)
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.False(policy.ShouldInvokeLobbyConfirmationDirectly(buttonName, buttonText, menuPageName));
    }

    [Fact]
    public void ShouldInvokeLobbyConfirmationDirectlyReturnsFalseWhenDisabled()
    {
        var policy = new MorePlayersPolicy(isEnabled: false, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.False(policy.ShouldInvokeLobbyConfirmationDirectly("Menu Button - Private Game", "Private Game", "Menu Page Main(Clone)"));
    }

    [Fact]
    public void ShouldInvokeServerSelectionDirectlyReturnsFalse()
    {
        var policy = new MorePlayersPolicy(isEnabled: true, configuredMaxPlayers: 12, hardLimit: 16);

        Assert.False(policy.ShouldInvokeServerSelectionDirectly("Menu Element Server"));
    }

    [Fact]
    public void ShouldPatchNetworkRoomFlowReturnsFalseByDefault()
    {
        Assert.False(MorePlayersPolicy.ShouldPatchNetworkRoomFlow(patchNetworkRoomFlow: false));
    }

    [Fact]
    public void ShouldPatchNetworkRoomFlowRequiresExplicitOptIn()
    {
        Assert.True(MorePlayersPolicy.ShouldPatchNetworkRoomFlow(patchNetworkRoomFlow: true));
    }
}
