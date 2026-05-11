using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerAvatar), "PlayerDeath")]
internal static class PlayerAvatarDeathPatch
{
    private static void Prefix(PlayerAvatar __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordPlayerDeath(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("PlayerAvatarDeathPatch patch failed", ex);
        }
    }
}
