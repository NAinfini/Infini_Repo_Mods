using HarmonyLib;

namespace InfiniExtractionControl;

[HarmonyPatch(typeof(ExtractionPoint), "Start")]
internal static class ExtractionPointStartPatch
{
    private static void Postfix(ExtractionPoint __instance)
    {
        InfiniExtractionControlPlugin.EnsureConfirmButton(__instance);
    }
}
