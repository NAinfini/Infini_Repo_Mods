using HarmonyLib;

namespace InfiniFlashlightQol;

[HarmonyPatch(typeof(FlashlightController), "Update")]
internal static class FlashlightControllerUpdatePatch
{
    private static void Postfix(FlashlightController __instance)
    {
        InfiniFlashlightQolPlugin.Apply(__instance);
    }
}
