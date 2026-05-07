using HarmonyLib;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerGrabStrength), "Upgrade")]
internal static class ItemUpgradePlayerGrabStrengthPatch
{
    private static void Postfix(ItemUpgradePlayerGrabStrength __instance)
    {
        UpgradePatchHelpers.Record("player-grab-strength", __instance);
    }
}
