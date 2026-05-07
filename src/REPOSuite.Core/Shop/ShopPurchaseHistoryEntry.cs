namespace REPOSuite.Core.Shop;

public sealed class ShopPurchaseHistoryEntry
{
    public ShopPurchaseHistoryEntry(string itemName, int count)
    {
        ItemName = string.IsNullOrWhiteSpace(itemName) ? "unknown" : itemName.Trim();
        Count = count < 0 ? 0 : count;
    }

    public string ItemName { get; }

    public int Count { get; }
}
