using HarmonyLib;

namespace REPOSuite.Plugin.Shop;

[HarmonyPatch(typeof(ShopManager), "UpgradeValueGet")]
internal static class ShopManagerUpgradeValuePatch
{
    private static void Postfix(ref float __result)
    {
        __result = ShopImprovementsModule.Instance?.ApplyUpgradePrice(__result) ?? __result;
    }
}
