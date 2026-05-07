using HarmonyLib;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(NetworkConnect), "CreateLobby")]
internal static class NetworkConnectCreateLobbyPatch
{
    private static void Prefix()
    {
        InfiniMorePlayersPlugin.Apply(GameManager.instance);
    }
}
