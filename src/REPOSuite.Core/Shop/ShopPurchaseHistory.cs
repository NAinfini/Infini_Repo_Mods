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
        return string.Join("|", CreateSnapshot().Select(entry => $"{entry.ItemName}:{entry.Count}"));
    }

    public void MergeSerializedSnapshot(string snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot))
        {
            return;
        }

        foreach (var token in snapshot.Split('|'))
        {
            var parts = token.Split(':');
            if (parts.Length != 2 || !int.TryParse(parts[1], out var count))
            {
                continue;
            }

            var itemName = NormalizeItemName(parts[0]);
            _counts[itemName] = Math.Max(GetCount(itemName), Math.Max(0, count));
        }
    }

    private static string NormalizeItemName(string itemName)
    {
        return string.IsNullOrWhiteSpace(itemName) ? "unknown" : itemName.Trim();
    }
}
