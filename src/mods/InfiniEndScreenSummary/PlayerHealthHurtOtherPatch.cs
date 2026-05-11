using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerHealth), "HurtOther")]
internal static class PlayerHealthHurtOtherPatch
{
    private static void Prefix(PlayerHealth __instance, int damage)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordPlayerDamage(__instance, damage);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("PlayerHealthHurtOtherPatch patch failed", ex);
        }
    }
}
