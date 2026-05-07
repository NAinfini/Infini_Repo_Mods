using HarmonyLib;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShopInitialize")]
internal static class ShopManagerInitializePatch
{
    private static void Prefix(ShopManager __instance)
    {
        InfiniShopImprovementsPlugin.ApplyStockOverrides(__instance);
    }
}
