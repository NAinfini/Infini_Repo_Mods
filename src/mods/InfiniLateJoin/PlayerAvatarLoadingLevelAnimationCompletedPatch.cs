using HarmonyLib;
using Photon.Pun;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(PlayerAvatar), "LoadingLevelAnimationCompletedRPC")]
internal static class PlayerAvatarLoadingLevelAnimationCompletedPatch
{
    private static void Postfix(PlayerAvatar __instance, PhotonMessageInfo _info)
    {
        InfiniLateJoinPlugin.HandlePlayerLoadingCompleted(__instance, _info);
    }
}
