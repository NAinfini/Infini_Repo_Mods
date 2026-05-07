using HarmonyLib;

namespace InfiniPerformanceGuard;

[HarmonyPatch(typeof(NetworkConnect), "TryJoiningRoom")]
internal static class NetworkConnectJoinPatch
{
    private static void Prefix()
    {
        InfiniPerformanceGuardPlugin.MarkJoinStarted();
    }
}
