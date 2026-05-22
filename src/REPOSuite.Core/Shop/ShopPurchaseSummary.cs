using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace REPOSuite.Core.Shop;

public sealed class ShopPurchaseSummary
{
    public ShopPurchaseSummary(int totalPurchases, IReadOnlyList<ShopPurchaseHistoryEntry> topItems)
    {
        TotalPurchases = Math.Max(0, totalPurchases);
        TopItems = topItems ?? Array.Empty<ShopPurchaseHistoryEntry>();
    }

    public int TotalPurchases { get; }

    public IReadOnlyList<ShopPurchaseHistoryEntry> TopItems { get; }

    public string TotalPurchasesText =>
        string.Concat(TotalPurchases.ToString(CultureInfo.InvariantCulture), TotalPurchases == 1 ? " team pick" : " team picks");

    public string CompactText =>
        TopItems.Count == 0
            ? "No team purchases yet"
            : string.Join(", ", TopItems.Select(entry => string.Concat(entry.ItemName, " x", entry.Count.ToString(CultureInfo.InvariantCulture))));
}
