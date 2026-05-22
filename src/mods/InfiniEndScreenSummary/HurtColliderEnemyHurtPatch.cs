using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(HurtCollider), "EnemyHurt")]
internal static class HurtColliderEnemyHurtPatch
{
    private static void Prefix(HurtCollider __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.SetPendingHurtColliderPlayer(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("HurtColliderEnemyHurtPatch patch failed", ex);
        }
    }

    private static void Postfix()
    {
        InfiniEndScreenSummaryPlugin.PendingHurtColliderPlayer = null;
    }
}
