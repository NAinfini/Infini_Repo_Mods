using HarmonyLib;

namespace REPOSuite.Plugin.Shop;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemAdd")]
internal static class ShopManagerShoppingListItemAddPatch
{
    private static void Postfix(ItemAttributes item)
    {
        ShopImprovementsModule.Instance?.RecordAdded(item);
    }
}
