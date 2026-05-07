using REPOSuite.Core.LateJoin;

namespace REPOSuite.Core.Tests.LateJoin;

public sealed class LateJoinLobbyPolicyTests
{
    [Fact]
    public void ShouldOpenRoomAllowsActiveLevelWhenConfigured()
    {
        var policy = new LateJoinLobbyPolicy(
            allowInTruck: true,
            allowInShop: true,
            allowInLevel: true,
            allowInArena: false);

        Assert.True(policy.ShouldOpenRoom(LateJoinSceneKind.Level, levelFailed: false));
    }

    [Fact]
    public void ShouldOpenRoomBlocksActiveLevelWhenDisabled()
    {
        var policy = new LateJoinLobbyPolicy(
            allowInTruck: true,
            allowInShop: true,
            allowInLevel: false,
            allowInArena: false);

        Assert.False(policy.ShouldOpenRoom(LateJoinSceneKind.Level, levelFailed: false));
    }

    [Fact]
    public void ShouldOpenRoomBlocksFailedNonLobbyLevel()
    {
        var policy = new LateJoinLobbyPolicy(
            allowInTruck: true,
            allowInShop: true,
            allowInLevel: true,
            allowInArena: true);

        Assert.False(policy.ShouldOpenRoom(LateJoinSceneKind.Level, levelFailed: true));
    }
}
