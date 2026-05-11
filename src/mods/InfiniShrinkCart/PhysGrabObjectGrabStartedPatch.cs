using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObject), "GrabStarted")]
internal static class PhysGrabObjectGrabStartedPatch
{
    private static void Postfix(PhysGrabObject __instance)
    {
        try
        {
            InfiniShrinkCartPlugin.UpdateObjectState(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabObjectGrabStartedPatch patch failed", ex);
        }
    }
}
