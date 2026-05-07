using HarmonyLib;

namespace REPOSuite.Plugin.Upgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerExtraJump), "Upgrade")]
internal static class ItemUpgradePlayerExtraJumpPatch
{
    private static void Postfix(ItemUpgradePlayerExtraJump __instance)
    {
        UpgradePatchHelpers.Record("player-extra-jump", __instance);
    }
}
