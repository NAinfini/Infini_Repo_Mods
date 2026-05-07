using HarmonyLib;

namespace REPOSuite.Plugin.Diagnostics;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinRandomFailed")]
internal static class NetworkConnectJoinRandomFailedPatch
{
    private static void Prefix(short returnCode, string cause)
    {
        PerformanceGuardModule.Instance?.ReportJoinFailed(returnCode, cause);
    }
}
