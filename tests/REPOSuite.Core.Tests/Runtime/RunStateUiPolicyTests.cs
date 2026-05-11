using REPOSuite.Core.Runtime;
using Xunit;

namespace REPOSuite.Core.Tests.Runtime;

public sealed class RunStateUiPolicyTests
{
    [Fact]
    public void ShouldShowObjectiveHudRejectsSplashAndMainMenu()
    {
        Assert.False(RunStateUiPolicy.ShouldShowObjectiveHud(
            isLobbyMenu: false,
            isLobby: false,
            isShop: false,
            isLevel: false,
            isArena: false));

        Assert.False(RunStateUiPolicy.ShouldShowObjectiveHud(
            isLobbyMenu: true,
            isLobby: false,
            isShop: false,
            isLevel: false,
            isArena: false));
    }

    [Theory]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, false, true)]
    public void ShouldShowObjectiveHudAcceptsPlayableRunStates(bool isLobby, bool isShop, bool isLevel, bool isArena)
    {
        Assert.True(RunStateUiPolicy.ShouldShowObjectiveHud(
            isLobbyMenu: false,
            isLobby: isLobby,
            isShop: isShop,
            isLevel: isLevel,
            isArena: isArena));
    }

    [Fact]
    public void ShouldRunPlayerGameplayHooksRejectsSplashMainMenuAndLobbyMenu()
    {
        Assert.False(RunStateUiPolicy.ShouldRunPlayerGameplayHooks(
            isLobbyMenu: false,
            isLobby: false,
            isShop: false,
            isLevel: false,
            isArena: false));

        Assert.False(RunStateUiPolicy.ShouldRunPlayerGameplayHooks(
            isLobbyMenu: true,
            isLobby: false,
            isShop: false,
            isLevel: false,
            isArena: false));
    }

    [Theory]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, false, true)]
    public void ShouldRunPlayerGameplayHooksAcceptsPlayableRunStates(bool isLobby, bool isShop, bool isLevel, bool isArena)
    {
        Assert.True(RunStateUiPolicy.ShouldRunPlayerGameplayHooks(
            isLobbyMenu: false,
            isLobby: isLobby,
            isShop: isShop,
            isLevel: isLevel,
            isArena: isArena));
    }

    [Fact]
    public void ShouldLogEndScreenSummaryRejectsMenuToLobbyTransition()
    {
        Assert.False(RunStateUiPolicy.ShouldLogEndScreenSummary(
            completedLevel: true,
            levelFailed: false,
            isLobbyMenu: false,
            isLobby: false,
            isShop: false,
            isLevel: false,
            isArena: false));
    }

    [Fact]
    public void ShouldLogEndScreenSummaryAcceptsCompletedPlayableLevel()
    {
        Assert.True(RunStateUiPolicy.ShouldLogEndScreenSummary(
            completedLevel: true,
            levelFailed: false,
            isLobbyMenu: false,
            isLobby: false,
            isShop: false,
            isLevel: true,
            isArena: false));
    }
}
