using HarmonyLib;
using Photon.Realtime;

namespace REPOSuite.Plugin.Diagnostics;

[HarmonyPatch(typeof(NetworkConnect), "OnDisconnected")]
internal static class NetworkConnectDisconnectedPatch
{
    private static void Prefix(DisconnectCause cause)
    {
        PerformanceGuardModule.Instance?.ReportDisconnected(cause.ToString());
    }
}
