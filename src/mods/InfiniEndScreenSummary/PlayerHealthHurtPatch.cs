using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static void Prefix(PlayerHealth __instance, int damage)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordPlayerDamage(__instance, damage);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("PlayerHealthHurtPatch patch failed", ex);
        }
    }
}
