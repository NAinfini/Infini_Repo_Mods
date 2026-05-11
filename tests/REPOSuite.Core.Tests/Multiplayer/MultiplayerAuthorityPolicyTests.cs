using REPOSuite.Core.Multiplayer;
using Xunit;

namespace REPOSuite.Core.Tests.Multiplayer;

public sealed class MultiplayerAuthorityPolicyTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void CanWriteRoomPropertiesRequiresInRoomMasterClient(bool isInRoom, bool isMasterClient, bool expected)
    {
        Assert.Equal(expected, MultiplayerAuthorityPolicy.CanWriteRoomProperties(isInRoom, isMasterClient));
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void CanRecordAuthoritativeStateAllowsSingleplayerOrHost(bool isMultiplayer, bool isMasterClient, bool expected)
    {
        Assert.Equal(expected, MultiplayerAuthorityPolicy.CanRecordAuthoritativeState(isMultiplayer, isMasterClient));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void CanBroadcastClientEventRequiresRoom(bool isInRoom, bool expected)
    {
        Assert.Equal(expected, MultiplayerAuthorityPolicy.CanBroadcastClientEvent(isInRoom));
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void CanMutateLocalPlayerAllowsSingleplayerOrLocalPlayer(bool isMultiplayer, bool isLocalPlayer, bool expected)
    {
        Assert.Equal(expected, MultiplayerAuthorityPolicy.CanMutateLocalPlayer(isMultiplayer, isLocalPlayer));
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void CanRunAuthoritativeMutationAllowsSingleplayerOrHost(bool isMultiplayer, bool isMasterClient, bool expected)
    {
        Assert.Equal(expected, MultiplayerAuthorityPolicy.CanRunAuthoritativeMutation(isMultiplayer, isMasterClient));
    }
}
