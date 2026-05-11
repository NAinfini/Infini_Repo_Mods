using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "Break")]
internal static class PhysGrabObjectImpactDetectorBreakPatch
{
    private static bool Prefix(PhysGrabObjectImpactDetector __instance)
    {
        try
        {
            return InfiniSafeZoneProtectionPlugin.ShouldAllowValuableDamage(__instance);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PhysGrabObjectImpactDetector.Break patch failed", ex);
            return true;
        }
    }
}
