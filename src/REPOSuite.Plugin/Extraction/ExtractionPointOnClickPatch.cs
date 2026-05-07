using HarmonyLib;

namespace REPOSuite.Plugin.Extraction;

[HarmonyPatch(typeof(ExtractionPoint), "OnClick")]
internal static class ExtractionPointOnClickPatch
{
    private static bool Prefix(ExtractionPoint __instance)
    {
        return ExtractionControlModule.Instance?.ShouldAllowClick(__instance) != false;
    }
}
