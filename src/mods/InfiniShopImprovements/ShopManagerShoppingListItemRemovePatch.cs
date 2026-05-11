using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemRemove")]
internal static class ShopManagerShoppingListItemRemovePatch
{
    private static void Postfix(ItemAttributes item)
    {
        try
        {
            InfiniShopImprovementsPlugin.RecordRemoved(item);
        }
        catch (Exception ex)
        {
            InfiniShopImprovementsPlugin.Log.Error("ShoppingListItemRemove patch failed", ex);
        }
    }
}
