using HarmonyLib;

namespace REPOSuite.Plugin.Diagnostics;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinRoomFailed")]
internal static class NetworkConnectJoinFailedPatch
{
    private static void Prefix(short returnCode, string cause)
    {
        PerformanceGuardModule.Instance?.ReportJoinFailed(returnCode, cause);
    }
}
