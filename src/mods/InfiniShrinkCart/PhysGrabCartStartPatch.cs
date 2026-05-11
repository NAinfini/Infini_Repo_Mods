using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabCart), "Start")]
internal static class PhysGrabCartStartPatch
{
    private static void Postfix(PhysGrabCart __instance)
    {
        try
        {
            InfiniShrinkCartPlugin.RegisterCart(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabCartStartPatch patch failed", ex);
        }
    }
}
