using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(ValuableObject), "DollarValueSetRPC")]
internal static class ValuableObjectDollarValueSetRpcPatch
{
    private static void Postfix(ValuableObject __instance)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.TrackValuable(__instance);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("ValuableObjectDollarValueSetRpcPatch patch failed", ex);
        }
    }
}
