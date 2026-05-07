using HarmonyLib;

namespace REPOSuite.Plugin.Extraction;

[HarmonyPatch(typeof(ExtractionPoint), "Start")]
internal static class ExtractionPointStartPatch
{
    private static void Postfix(ExtractionPoint __instance)
    {
        ExtractionControlModule.Instance?.EnsureConfirmButton(__instance);
    }
}
