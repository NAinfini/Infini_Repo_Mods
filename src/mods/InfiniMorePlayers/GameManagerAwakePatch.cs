using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniMorePlayers;

[HarmonyPatch(typeof(GameManager), "Awake")]
internal static class GameManagerAwakePatch
{
    private static void Postfix(GameManager __instance)
    {
        try
        {
            InfiniMorePlayersPlugin.Apply(__instance);
        }
        catch (Exception ex)
        {
            InfiniMorePlayersPlugin.Log.Error("GameManager.Awake patch failed", ex);
        }
    }
}
