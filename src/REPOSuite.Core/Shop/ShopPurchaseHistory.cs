using System;
using System.Collections.Generic;

namespace REPOSuite.Core.Shop;

public sealed class ShopPurchaseHistory
{
    private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);

    public void RecordAdded(string itemName)
    {
        var normalizedItemName = NormalizeItemName(itemName);
        _counts[normalizedItemName] = GetCount(normalizedItemName) + 1;
    }

    public void RecordRemoved(string itemName)
    {
        var normalizedItemName = NormalizeItemName(itemName);
        _counts[normalizedItemName] = Math.Max(0, GetCount(normalizedItemName) - 1);
    }

    public int GetCount(string itemName)
    {
        return _counts.TryGetValue(NormalizeItemName(itemName), out var count) ? count : 0;
    }

    private static string NormalizeItemName(string itemName)
    {
        return string.IsNullOrWhiteSpace(itemName) ? "unknown" : itemName.Trim();
    }
}
