using HarmonyLib;

namespace REPOSuite.Plugin.Revive;

[HarmonyPatch(typeof(PlayerDeathHead), "Update")]
internal static class PlayerDeathHeadUpdatePatch
{
    private static void Postfix(PlayerDeathHead __instance)
    {
        ReviveHeadModule.Instance?.Tick(__instance);
    }
}
