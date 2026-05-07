using HarmonyLib;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerHealth), "Upgrade")]
internal static class ItemUpgradePlayerHealthPatch
{
    private static void Postfix(ItemUpgradePlayerHealth __instance)
    {
        UpgradePatchHelpers.Record("player-health", __instance);
    }
}
