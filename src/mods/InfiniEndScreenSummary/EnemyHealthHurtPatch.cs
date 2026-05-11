using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(EnemyHealth), "Hurt")]
internal static class EnemyHealthHurtPatch
{
    private static void Prefix(EnemyHealth __instance, int _damage)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordEnemyDamage(__instance, _damage);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("EnemyHealthHurtPatch patch failed", ex);
        }
    }
}
