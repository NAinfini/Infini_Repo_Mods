using HarmonyLib;

namespace InfiniSharedHealthPacks;

[HarmonyPatch(typeof(ItemHealthPack), "UsedRPC")]
internal static class ItemHealthPackUsedPatch
{
    private static void Postfix(ItemHealthPack __instance)
    {
        InfiniSharedHealthPacksPlugin.ShareHeal(__instance);
    }
}
