using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "BreakRPC")]
internal static class PhysGrabObjectImpactDetectorBreakRpcPatch
{
    private static void Prefix(PhysGrabObjectImpactDetector __instance, float valueLost)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordValueLost(__instance, valueLost);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("PhysGrabObjectImpactDetectorBreakRpcPatch patch failed", ex);
        }
    }
}
