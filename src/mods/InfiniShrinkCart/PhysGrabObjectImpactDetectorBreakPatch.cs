using HarmonyLib;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "Break")]
internal static class PhysGrabObjectImpactDetectorBreakPatch
{
    private static bool Prefix(PhysGrabObjectImpactDetector __instance)
    {
        return InfiniShrinkCartPlugin.ShouldAllowValueLoss(__instance);
    }
}
