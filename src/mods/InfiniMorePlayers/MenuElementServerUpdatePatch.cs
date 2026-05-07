using HarmonyLib;
using UnityEngine;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(MenuElementServer), "Update")]
internal static class MenuElementServerUpdatePatch
{
    private static bool Prefix(MenuElementServer __instance)
    {
        return InfiniMorePlayersPlugin.HandleServerElementSelection(__instance);
    }
}
