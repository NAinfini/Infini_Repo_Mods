using HarmonyLib;

namespace InfiniReviveHead;

[HarmonyPatch(typeof(PlayerDeathHead), "Update")]
internal static class PlayerDeathHeadUpdatePatch
{
    private static void Postfix(PlayerDeathHead __instance)
    {
        InfiniReviveHeadPlugin.Tick(__instance);
    }
}
