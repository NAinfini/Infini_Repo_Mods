using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.EndScreen;

public static class ValuableAttributionAllocator
{
    public static IReadOnlyList<ValuableAttributionShare> AllocateByWeights(IEnumerable<KeyValuePair<string, float>> playerWeights, int totalValue)
    {
        if (playerWeights is null)
        {
            throw new ArgumentNullException(nameof(playerWeights));
        }

        var normalizedValue = Math.Max(0, totalValue);
        if (normalizedValue == 0)
        {
            return Array.Empty<ValuableAttributionShare>();
        }

        var weights = playerWeights
            .GroupBy(pair => LevelSummary.NormalizePlayerId(pair.Key), StringComparer.Ordinal)
            .Select(group => new { PlayerId = group.Key, Weight = group.Sum(pair => Math.Max(0, pair.Value)) })
            .Where(pair => pair.Weight > 0)
            .OrderBy(pair => pair.PlayerId, StringComparer.Ordinal)
            .ToArray();

        if (weights.Length == 0)
        {
            return Array.Empty<ValuableAttributionShare>();
        }

        var totalWeight = weights.Sum(pair => pair.Weight);
        var allocated = 0;
        var shares = new List<MutableShare>(weights.Length);

        foreach (var weight in weights)
        {
            var exact = normalizedValue * (weight.Weight / totalWeight);
            var roundedDown = (int)Math.Floor(exact);
            allocated += roundedDown;
            shares.Add(new MutableShare(weight.PlayerId, roundedDown, exact - roundedDown));
        }

        var remainder = normalizedValue - allocated;
        foreach (var share in shares.OrderByDescending(share => share.Remainder).ThenBy(share => share.PlayerId, StringComparer.Ordinal))
        {
            if (remainder <= 0)
            {
                break;
            }

            share.Value++;
            remainder--;
        }

        return shares
            .Where(share => share.Value > 0)
            .OrderBy(share => share.PlayerId, StringComparer.Ordinal)
            .Select(share => new ValuableAttributionShare(share.PlayerId, share.Value))
            .ToArray();
    }

    private sealed class MutableShare
    {
        public MutableShare(string playerId, int value, double remainder)
        {
            PlayerId = playerId;
            Value = value;
            Remainder = remainder;
        }

        public string PlayerId { get; }

        public int Value { get; set; }

        public double Remainder { get; }
    }
}
