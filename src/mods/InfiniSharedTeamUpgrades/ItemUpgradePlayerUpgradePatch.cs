using HarmonyLib;
using System.Collections.Generic;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgrade), "PlayerUpgrade")]
internal static class ItemUpgradePlayerUpgradePatch
{
    private static void Prefix(out Dictionary<string, int> __state)
    {
        __state = InfiniSharedTeamUpgradesPlugin.CaptureTeamUpgradeMaximums();
    }

    private static void Postfix(Dictionary<string, int> __state)
    {
        InfiniSharedTeamUpgradesPlugin.SyncNewUpgradeDiffs(__state);
    }
}
