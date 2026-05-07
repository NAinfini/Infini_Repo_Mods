using HarmonyLib;

namespace InfiniExtractionControl;

[HarmonyPatch(typeof(ExtractionPoint), "OnClick")]
internal static class ExtractionPointOnClickPatch
{
    private static bool Prefix(ExtractionPoint __instance)
    {
        return InfiniExtractionControlPlugin.ShouldAllowClick(__instance);
    }
}
