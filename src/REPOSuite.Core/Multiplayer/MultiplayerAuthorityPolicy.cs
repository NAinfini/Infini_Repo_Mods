namespace REPOSuite.Core.Multiplayer;

public static class MultiplayerAuthorityPolicy
{
    public static bool CanWriteRoomProperties(bool isInRoom, bool isMasterClient)
    {
        return isInRoom && isMasterClient;
    }

    public static bool CanRecordAuthoritativeState(bool isMultiplayer, bool isMasterClient)
    {
        return !isMultiplayer || isMasterClient;
    }

    public static bool CanBroadcastClientEvent(bool isInRoom)
    {
        return isInRoom;
    }

    public static bool CanMutateLocalPlayer(bool isMultiplayer, bool isLocalPlayer)
    {
        return !isMultiplayer || isLocalPlayer;
    }

    public static bool CanRunAuthoritativeMutation(bool isMultiplayer, bool isMasterClient)
    {
        return !isMultiplayer || isMasterClient;
    }
}
