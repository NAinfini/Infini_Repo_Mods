using HarmonyLib;

namespace REPOSuite.Plugin.Upgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerHealth), "Upgrade")]
internal static class ItemUpgradePlayerHealthPatch
{
    private static void Postfix(ItemUpgradePlayerHealth __instance)
    {
        UpgradePatchHelpers.Record("player-health", __instance);
    }
}
