using HarmonyLib;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(PlayerAvatar), "Spawn")]
internal static class PlayerAvatarSpawnPatch
{
    private static bool Prefix(PlayerAvatar __instance)
    {
        return InfiniLateJoinPlugin.ShouldAllowSpawnCall(__instance);
    }
}
