using HarmonyLib;

namespace InfiniSharedTeamUpgrades;

[HarmonyPatch(typeof(PlayerAvatar), "Start")]
internal static class PlayerAvatarStartPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        InfiniSharedTeamUpgradesPlugin.SyncLateJoiner(__instance);
    }
}
