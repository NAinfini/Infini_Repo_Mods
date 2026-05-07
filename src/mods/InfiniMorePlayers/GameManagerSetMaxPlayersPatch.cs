using HarmonyLib;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(GameManager), "SetMaxPlayers")]
internal static class GameManagerSetMaxPlayersPatch
{
    private static void Postfix(GameManager __instance)
    {
        InfiniMorePlayersPlugin.Apply(__instance);
    }
}
