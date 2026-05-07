using HarmonyLib;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemRemove")]
internal static class ShopManagerShoppingListItemRemovePatch
{
    private static void Postfix(ItemAttributes item)
    {
        InfiniShopImprovementsPlugin.RecordRemoved(item);
    }
}
