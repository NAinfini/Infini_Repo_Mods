using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(EnemyHealth), "Death")]
internal static class EnemyHealthDeathPatch
{
    private static void Prefix(EnemyHealth __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordEnemyDeath(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("EnemyHealthDeathPatch patch failed", ex);
        }
    }
}
