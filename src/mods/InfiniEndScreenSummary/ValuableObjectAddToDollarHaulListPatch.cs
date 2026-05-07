using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(ValuableObject), "AddToDollarHaulList")]
internal static class ValuableObjectAddToDollarHaulListPatch
{
    private static void Prefix(ValuableObject __instance)
    {
        InfiniEndScreenSummaryPlugin.RecordValuableExtracted(__instance);
    }
}
