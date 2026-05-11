using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(ValuableObject), "Start")]
internal static class ValuableObjectStartPatch
{
    private static void Postfix(ValuableObject __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.TrackValuable(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("ValuableObjectStartPatch patch failed", ex);
        }
    }
}
