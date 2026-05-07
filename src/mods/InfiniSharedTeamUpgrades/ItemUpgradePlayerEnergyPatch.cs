using HarmonyLib;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgradePlayerEnergy), "Upgrade")]
internal static class ItemUpgradePlayerEnergyPatch
{
    private static void Postfix(ItemUpgradePlayerEnergy __instance)
    {
        UpgradePatchHelpers.Record("player-energy", __instance);
    }
}
