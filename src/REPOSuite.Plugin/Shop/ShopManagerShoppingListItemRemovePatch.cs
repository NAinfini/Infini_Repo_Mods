using HarmonyLib;

namespace REPOSuite.Plugin.Shop;

[HarmonyPatch(typeof(ShopManager), "ShoppingListItemRemove")]
internal static class ShopManagerShoppingListItemRemovePatch
{
    private static void Postfix(ItemAttributes item)
    {
        ShopImprovementsModule.Instance?.RecordRemoved(item);
    }
}
