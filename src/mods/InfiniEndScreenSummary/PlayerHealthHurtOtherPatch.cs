using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerHealth), "HurtOther")]
internal static class PlayerHealthHurtOtherPatch
{
    private static void Prefix(PlayerHealth __instance, int damage)
    {
        InfiniEndScreenSummaryPlugin.RecordPlayerDamage(__instance, damage);
    }
}
