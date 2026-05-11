using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShopInitialize")]
internal static class ShopManagerInitializePatch
{
    private static void Prefix(ShopManager __instance)
    {
        try
        {
            InfiniShopImprovementsPlugin.ResetRunState();
            InfiniShopImprovementsPlugin.ApplyStockOverrides(__instance);
        }
        catch (Exception ex)
        {
            InfiniShopImprovementsPlugin.Log.Error("ShopInitialize patch failed", ex);
        }
    }
}
