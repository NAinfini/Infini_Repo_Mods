using HarmonyLib;

namespace REPOSuite.Plugin.Upgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerGrabRange), "Upgrade")]
internal static class ItemUpgradePlayerGrabRangePatch
{
    private static void Postfix(ItemUpgradePlayerGrabRange __instance)
    {
        UpgradePatchHelpers.Record("player-grab-range", __instance);
    }
}
