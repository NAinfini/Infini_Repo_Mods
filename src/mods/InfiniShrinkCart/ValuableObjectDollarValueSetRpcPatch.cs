using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(ValuableObject), "DollarValueSetRPC")]
internal static class ValuableObjectDollarValueSetRpcPatch
{
    private static bool Prefix(ValuableObject __instance, float value)
    {
        try
        {
            return InfiniShrinkCartPlugin.ShouldAllowValueSetRpc(__instance, value);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("ValuableObjectDollarValueSetRpcPatch patch failed", ex);
            return true;
        }
    }
}
