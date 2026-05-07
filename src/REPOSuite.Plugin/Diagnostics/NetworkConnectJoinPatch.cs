using HarmonyLib;

namespace REPOSuite.Plugin.Diagnostics;

[HarmonyPatch(typeof(NetworkConnect), "TryJoiningRoom")]
internal static class NetworkConnectJoinPatch
{
    private static void Prefix()
    {
        PerformanceGuardModule.Instance?.MarkJoinStarted();
    }
}
