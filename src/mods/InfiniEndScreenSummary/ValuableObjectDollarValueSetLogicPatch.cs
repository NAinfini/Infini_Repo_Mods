using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(ValuableObject), "DollarValueSetLogic")]
internal static class ValuableObjectDollarValueSetLogicPatch
{
    private static void Postfix(ValuableObject __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.TrackValuable(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("ValuableObjectDollarValueSetLogicPatch patch failed", ex);
        }
    }
}
