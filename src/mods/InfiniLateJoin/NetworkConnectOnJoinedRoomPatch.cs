using HarmonyLib;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinedRoom")]
internal static class NetworkConnectOnJoinedRoomPatch
{
    private static void Postfix()
    {
        InfiniLateJoinPlugin.HandleJoinedRoom();
    }
}
