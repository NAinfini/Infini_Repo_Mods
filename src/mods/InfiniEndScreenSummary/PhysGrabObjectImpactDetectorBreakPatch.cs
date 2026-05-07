using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "Break")]
internal static class PhysGrabObjectImpactDetectorBreakPatch
{
    private static void Prefix(PhysGrabObjectImpactDetector __instance, float valueLost)
    {
        InfiniEndScreenSummaryPlugin.RecordValueLost(__instance, valueLost);
    }
}
