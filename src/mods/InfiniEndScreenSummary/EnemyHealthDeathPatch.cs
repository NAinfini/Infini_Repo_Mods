using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(EnemyHealth), "Death")]
internal static class EnemyHealthDeathPatch
{
    private static void Prefix(EnemyHealth __instance)
    {
        InfiniEndScreenSummaryPlugin.RecordEnemyDeath(__instance);
    }
}
