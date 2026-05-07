using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(EnemyHealth), "Hurt")]
internal static class EnemyHealthHurtPatch
{
    private static void Prefix(EnemyHealth __instance, int _damage)
    {
        InfiniEndScreenSummaryPlugin.RecordEnemyDamage(__instance, _damage);
    }
}
