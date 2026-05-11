using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "BreakRPC")]
internal static class PhysGrabObjectImpactDetectorBreakRpcPatch
{
    private static bool Prefix(PhysGrabObjectImpactDetector __instance)
    {
        try
        {
            return InfiniShrinkCartPlugin.ShouldAllowBreakRpc(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabObjectImpactDetectorBreakRpcPatch patch failed", ex);
            return true;
        }
    }
}
