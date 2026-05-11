using System;
using System.Collections.Generic;
using HarmonyLib;
using InfiniCore;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(ItemUpgrade), "PlayerUpgrade")]
internal static class ItemUpgradePlayerUpgradePatch
{
    private static readonly AccessTools.FieldRef<ItemUpgrade, ItemToggle>? ItemToggleRef =
        SafeAccessTools.SafeFieldRef<ItemUpgrade, ItemToggle>("itemToggle");

    private static readonly AccessTools.FieldRef<ItemToggle, int>? PlayerTogglePhotonIdRef =
        SafeAccessTools.SafeFieldRef<ItemToggle, int>("playerTogglePhotonID");

    private static void Prefix(ItemUpgrade __instance, out (string steamId, Dictionary<string, int>? snapshot) __state)
    {
        __state = default;
        try
        {
            if (!InfiniSharedTeamUpgradesPlugin.IsEnabled) return;
            if (!SemiFunc.IsMasterClientOrSingleplayer()) return;
            if (ItemToggleRef == null || PlayerTogglePhotonIdRef == null) return;

            var toggle = ItemToggleRef(__instance);
            if (toggle == null || !toggle.toggleState) return;

            var photonId = PlayerTogglePhotonIdRef(toggle);
            var avatar = SemiFunc.PlayerAvatarGetFromPhotonID(photonId);
            if (avatar == null) return;

            var steamId = SemiFunc.PlayerGetSteamID(avatar);
            if (string.IsNullOrEmpty(steamId)) return;

            __state = (steamId, InfiniSharedTeamUpgradesPlugin.SnapshotUpgradeLevels(steamId));
        }
        catch (Exception ex)
        {
            InfiniSharedTeamUpgradesPlugin.Log.Error("ItemUpgrade.PlayerUpgrade prefix failed", ex);
        }
    }

    private static void Postfix(ref (string steamId, Dictionary<string, int>? snapshot) __state)
    {
        try
        {
            if (__state.snapshot == null || string.IsNullOrEmpty(__state.steamId)) return;
            InfiniSharedTeamUpgradesPlugin.ApplyTeamUpgrade(__state.steamId, __state.snapshot);
        }
        catch (Exception ex)
        {
            InfiniSharedTeamUpgradesPlugin.Log.Error("ItemUpgrade.PlayerUpgrade postfix failed", ex);
        }
    }
}
