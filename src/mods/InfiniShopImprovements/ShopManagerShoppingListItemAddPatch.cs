using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemAdd")]
internal static class ShopManagerShoppingListItemAddPatch
{
    private static void Postfix(ItemAttributes item)
    {
        try
        {
            InfiniShopImprovementsPlugin.RecordAdded(item);
        }
        catch (Exception ex)
        {
            InfiniShopImprovementsPlugin.Log.Error("ShoppingListItemAdd patch failed", ex);
        }
    }
}
