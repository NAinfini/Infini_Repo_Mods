using HarmonyLib;

namespace InfiniPerformanceGuard;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinRoomFailed")]
internal static class NetworkConnectJoinFailedPatch
{
    private static void Prefix(short returnCode, string cause)
    {
        InfiniPerformanceGuardPlugin.ReportJoinFailed(returnCode, cause);
    }
}
