using HarmonyLib;

namespace InfiniShopImprovements;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemAdd")]
internal static class ShopManagerShoppingListItemAddPatch
{
    private static void Postfix(ItemAttributes item)
    {
        InfiniShopImprovementsPlugin.RecordAdded(item);
    }
}
