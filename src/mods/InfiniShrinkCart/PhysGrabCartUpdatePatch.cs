using HarmonyLib;

namespace InfiniShrinkCart;

[HarmonyPatch(typeof(PhysGrabCart), "Update")]
internal static class PhysGrabCartUpdatePatch
{
    private static void Postfix(PhysGrabCart __instance)
    {
        InfiniShrinkCartPlugin.TickCart(__instance);
    }
}
