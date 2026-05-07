using HarmonyLib;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "UpgradeValueGet")]
internal static class ShopManagerUpgradeValuePatch
{
    private static void Postfix(ref float __result)
    {
        __result = InfiniShopImprovementsPlugin.ApplyUpgradePrice(__result);
    }
}
