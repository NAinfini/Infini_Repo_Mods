using HarmonyLib;
using Photon.Realtime;

namespace InfiniPerformanceGuard;

[HarmonyPatch(typeof(NetworkConnect), "OnDisconnected")]
internal static class NetworkConnectDisconnectedPatch
{
    private static void Prefix(DisconnectCause cause)
    {
        InfiniPerformanceGuardPlugin.ReportDisconnected(cause.ToString());
    }
}
