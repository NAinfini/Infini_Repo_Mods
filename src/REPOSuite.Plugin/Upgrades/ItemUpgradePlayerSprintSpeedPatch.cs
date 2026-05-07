using HarmonyLib;

namespace REPOSuite.Plugin.Upgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerSprintSpeed), "Upgrade")]
internal static class ItemUpgradePlayerSprintSpeedPatch
{
    private static void Postfix(ItemUpgradePlayerSprintSpeed __instance)
    {
        UpgradePatchHelpers.Record("player-sprint-speed", __instance);
    }
}
