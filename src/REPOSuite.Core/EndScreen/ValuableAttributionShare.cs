using System;

namespace REPOSuite.Core.EndScreen;

public sealed class ValuableAttributionShare
{
    public ValuableAttributionShare(string playerId, int value)
    {
        PlayerId = LevelSummary.NormalizePlayerId(playerId);
        Value = Math.Max(0, value);
    }

    public string PlayerId { get; }

    public int Value { get; }
}
