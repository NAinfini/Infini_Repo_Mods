using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PhysGrabObject), "DestroyPhysGrabObjectRPC")]
internal static class PhysGrabObjectDestroyRpcPatch
{
    private static void Prefix(PhysGrabObject __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.RecordDestroyedValuable(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("PhysGrabObjectDestroyRpcPatch patch failed", ex);
        }
    }
}
