using HarmonyLib;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerExtraJump), "Upgrade")]
internal static class ItemUpgradePlayerExtraJumpPatch
{
    private static void Postfix(ItemUpgradePlayerExtraJump __instance)
    {
        UpgradePatchHelpers.Record("player-extra-jump", __instance);
    }
}
