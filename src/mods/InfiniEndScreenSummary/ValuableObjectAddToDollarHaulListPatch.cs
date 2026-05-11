using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(ValuableObject), "AddToDollarHaulList")]
internal static class ValuableObjectAddToDollarHaulListPatch
{
    private static void Prefix(ValuableObject __instance)
    {
        try
        {
            if (__instance != null)
                InfiniEndScreenSummaryPlugin.RecordValuableExtracted(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("ValuableObjectAddToDollarHaulList patch failed", ex);
        }
    }
}
