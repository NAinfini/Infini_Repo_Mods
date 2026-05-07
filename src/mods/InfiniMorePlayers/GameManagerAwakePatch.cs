using HarmonyLib;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(GameManager), "Awake")]
internal static class GameManagerAwakePatch
{
    private static void Postfix(GameManager __instance)
    {
        InfiniMorePlayersPlugin.Apply(__instance);
    }
}
