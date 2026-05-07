using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.EndScreen;

public sealed class LevelSummary
{
    public LevelSummary(float elapsedSeconds, IReadOnlyList<LevelSummaryPlayerStats> players)
    {
        ElapsedSeconds = Math.Max(0, elapsedSeconds);
        Players = players ?? Array.Empty<LevelSummaryPlayerStats>();
    }

    public float ElapsedSeconds { get; }

    public IReadOnlyList<LevelSummaryPlayerStats> Players { get; }

    public LevelSummaryPlayerStats GetPlayer(string playerId)
    {
        var normalizedPlayerId = NormalizePlayerId(playerId);
        return Players.FirstOrDefault(player => player.PlayerId == normalizedPlayerId)
            ?? new LevelSummaryPlayerStats(normalizedPlayerId, 0, 0, 0, 0, 0, 0, 0);
    }

    internal static string NormalizePlayerId(string playerId)
    {
        return string.IsNullOrWhiteSpace(playerId) ? "unknown" : playerId.Trim();
    }
}
