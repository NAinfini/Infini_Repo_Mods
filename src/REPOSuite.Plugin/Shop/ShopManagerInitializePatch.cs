using HarmonyLib;

namespace REPOSuite.Plugin.Shop;

[HarmonyPatch(typeof(ShopManager), "ShopInitialize")]
internal static class ShopManagerInitializePatch
{
    private static void Prefix(ShopManager __instance)
    {
        ShopImprovementsModule.Instance?.ApplyStockOverrides(__instance);
    }
}
