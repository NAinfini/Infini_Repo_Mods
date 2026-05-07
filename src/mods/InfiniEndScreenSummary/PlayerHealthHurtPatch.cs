using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static void Prefix(PlayerHealth __instance, int damage)
    {
        InfiniEndScreenSummaryPlugin.RecordPlayerDamage(__instance, damage);
    }
}
