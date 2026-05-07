using HarmonyLib;

namespace InfiniPerformanceGuard;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinRandomFailed")]
internal static class NetworkConnectJoinRandomFailedPatch
{
    private static void Prefix(short returnCode, string cause)
    {
        InfiniPerformanceGuardPlugin.ReportJoinFailed(returnCode, cause);
    }
}
