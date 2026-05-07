using HarmonyLib;

namespace REPOSuite.Plugin.Flashlight;

[HarmonyPatch(typeof(FlashlightController), "Update")]
internal static class FlashlightControllerUpdatePatch
{
    private static void Postfix(FlashlightController __instance)
    {
        FlashlightQolModule.Instance?.Apply(__instance);
    }
}
