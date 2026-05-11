using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "Break")]
internal static class PhysGrabObjectImpactDetectorBreakPatch
{
    private static bool Prefix(PhysGrabObjectImpactDetector __instance)
    {
        try
        {
            return InfiniShrinkCartPlugin.ShouldAllowValueLoss(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabObjectImpactDetectorBreakPatch patch failed", ex);
            return true;
        }
    }
}
