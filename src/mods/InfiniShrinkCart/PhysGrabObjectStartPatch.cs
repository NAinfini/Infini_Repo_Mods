using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObject), "Start")]
internal static class PhysGrabObjectStartPatch
{
    private static void Postfix(PhysGrabObject __instance)
    {
        try
        {
            InfiniShrinkCartPlugin.RegisterObject(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabObjectStartPatch patch failed", ex);
        }
    }
}
