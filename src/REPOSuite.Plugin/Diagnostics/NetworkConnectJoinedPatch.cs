using HarmonyLib;

namespace REPOSuite.Plugin.Diagnostics;

[HarmonyPatch(typeof(NetworkConnect), "OnJoinedRoom")]
internal static class NetworkConnectJoinedPatch
{
    private static void Postfix()
    {
        PerformanceGuardModule.Instance?.MarkJoinCompleted();
    }
}
