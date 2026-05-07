using HarmonyLib;

namespace InfiniSpectatorTools;

[HarmonyPatch(typeof(SpectateCamera), "Update")]
internal static class SpectateCameraUpdatePatch
{
    private static void Postfix(SpectateCamera __instance)
    {
        InfiniSpectatorToolsPlugin.ApplyCameraSettings(__instance);
        InfiniSpectatorToolsPlugin.HandleTargetInput(__instance);
    }
}
