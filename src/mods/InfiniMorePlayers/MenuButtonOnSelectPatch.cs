using HarmonyLib;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(MenuButton), "OnSelect")]
internal static class MenuButtonOnSelectPatch
{
    private static void Prefix(MenuButton __instance)
    {
        InfiniMorePlayersPlugin.DisableLobbyConfirmation(__instance);
    }
}
