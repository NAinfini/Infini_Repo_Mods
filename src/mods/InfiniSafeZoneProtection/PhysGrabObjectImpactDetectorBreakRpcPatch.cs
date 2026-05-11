using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "BreakRPC")]
internal static class PhysGrabObjectImpactDetectorBreakRpcPatch
{
    private static bool Prefix(PhysGrabObjectImpactDetector __instance)
    {
        try
        {
            return InfiniSafeZoneProtectionPlugin.ShouldAllowValuableDamage(__instance);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PhysGrabObjectImpactDetector.BreakRPC patch failed", ex);
            return true;
        }
    }
}
