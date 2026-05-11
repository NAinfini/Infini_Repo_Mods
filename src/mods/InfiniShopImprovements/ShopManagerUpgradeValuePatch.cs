using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "UpgradeValueGet")]
internal static class ShopManagerUpgradeValuePatch
{
    private static void Postfix(ref float __result)
    {
        try
        {
            __result = InfiniShopImprovementsPlugin.ApplyUpgradePrice(__result);
        }
        catch (Exception ex)
        {
            InfiniShopImprovementsPlugin.Log.Error("UpgradeValueGet patch failed", ex);
        }
    }
}
