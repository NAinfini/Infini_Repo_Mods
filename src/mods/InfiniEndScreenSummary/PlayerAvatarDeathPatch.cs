using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PlayerAvatar), "PlayerDeath")]
internal static class PlayerAvatarDeathPatch
{
    private static void Prefix(PlayerAvatar __instance)
    {
        InfiniEndScreenSummaryPlugin.RecordPlayerDeath(__instance);
    }
}
