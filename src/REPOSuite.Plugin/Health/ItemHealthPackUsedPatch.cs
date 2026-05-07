using HarmonyLib;

namespace REPOSuite.Plugin.Health;

[HarmonyPatch(typeof(ItemHealthPack), "UsedRPC")]
internal static class ItemHealthPackUsedPatch
{
    private static void Postfix(ItemHealthPack __instance)
    {
        SharedHealthPacksModule.Instance?.ShareHeal(__instance);
    }
}
