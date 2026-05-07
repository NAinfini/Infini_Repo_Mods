using HarmonyLib;

namespace InfiniPerformanceGuard;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinedRoom")]
internal static class NetworkConnectJoinedPatch
{
    private static void Postfix()
    {
        InfiniPerformanceGuardPlugin.MarkJoinCompleted();
    }
}
