using HarmonyLib;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(MenuPageLobby), "Update")]
internal static class MenuPageLobbyUpdatePatch
{
    private static void Postfix(MenuPageLobby __instance)
    {
        InfiniMorePlayersPlugin.ApplyLobbyUi(__instance);
    }
}
