using System;
using System.Collections.Generic;
using System.Linq;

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

    public IReadOnlyList<ShopPurchaseHistoryEntry> CreateSnapshot()
    {
        return _counts
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => new ShopPurchaseHistoryEntry(pair.Key, pair.Value))
            .ToArray();
    }

    public string CreateSummary()
    {
        var snapshot = CreateSnapshot();
        if (snapshot.Count == 0)
        {
            return "none";
        }

        return string.Join(", ", snapshot.Select(entry => $"{entry.ItemName}:{entry.Count}"));
    }

    public string SerializeSnapshot()
    {
        return string.Join("|", CreateSnapshot().Select(entry => $"{EncodeItemName(entry.ItemName)}:{entry.Count}"));
    }

    public ShopPurchaseSummary CreatePremiumSummary(int maxItems)
    {
        var snapshot = CreateSnapshot();
        return new ShopPurchaseSummary(
            snapshot.Sum(entry => entry.Count),
            snapshot
                .Where(entry => entry.Count > 0)
                .OrderByDescending(entry => entry.Count)
                .ThenBy(entry => entry.ItemName, StringComparer.Ordinal)
                .Take(Math.Max(1, maxItems))
                .ToArray());
    }

    public void MergeSerializedSnapshot(string snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot))
        {
            return;
        }

        foreach (var token in snapshot.Split('|'))
        {
            var separatorIndex = token.LastIndexOf(':');
            if (separatorIndex <= 0 || separatorIndex >= token.Length - 1)
            {
                continue;
            }

            var countText = token.Substring(separatorIndex + 1);
            if (!int.TryParse(countText, out var count))
            {
                continue;
            }

            var itemName = NormalizeItemName(DecodeItemName(token.Substring(0, separatorIndex)));
            _counts[itemName] = Math.Max(GetCount(itemName), Math.Max(0, count));
        }
    }

    private static string EncodeItemName(string itemName)
    {
        return Uri.EscapeDataString(itemName);
    }

    private static string DecodeItemName(string itemName)
    {
        return Uri.UnescapeDataString(itemName);
    }

    private static string NormalizeItemName(string itemName)
    {
        return string.IsNullOrWhiteSpace(itemName) ? "unknown" : itemName.Trim();
    }
}
