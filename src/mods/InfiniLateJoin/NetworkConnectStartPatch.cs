using HarmonyLib;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(NetworkConnect), "Start")]
internal static class NetworkConnectStartPatch
{
    private static void Prefix()
    {
        InfiniLateJoinPlugin.EnablePhotonSceneSync("NetworkConnect.Start");
    }
}
