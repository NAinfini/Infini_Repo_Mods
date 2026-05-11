using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabObject), "Update")]
internal static class PhysGrabObjectUpdatePatch
{
    private static void Postfix(PhysGrabObject __instance)
    {
        try
        {
            InfiniShrinkCartPlugin.UpdateObjectState(__instance);
        }
        catch (Exception ex)
        {
            InfiniShrinkCartPlugin.Log.Error("PhysGrabObjectUpdatePatch patch failed", ex);
        }
    }
}
