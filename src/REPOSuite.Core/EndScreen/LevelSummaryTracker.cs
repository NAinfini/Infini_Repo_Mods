using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.EndScreen;

public sealed class LevelSummaryTracker
{
    private readonly Dictionary<string, MutablePlayerStats> _players = new();

    public void RecordEnemyDamage(string playerId, int damage)
    {
        GetOrCreatePlayer(playerId).EnemyDamage += ClampAmount(damage);
    }

    public void RecordEnemyKill(string playerId)
    {
        GetOrCreatePlayer(playerId).EnemiesKilled++;
    }

    public void RecordValuableExtracted(string playerId, int value)
    {
        var player = GetOrCreatePlayer(playerId);
        player.ValuablesExtracted++;
        player.ValueExtracted += ClampAmount(value);
    }

    public void RecordValueLost(string playerId, int valueLost)
    {
        GetOrCreatePlayer(playerId).ValueLost += ClampAmount(valueLost);
    }

    public void RecordDeath(string playerId)
    {
        GetOrCreatePlayer(playerId).Deaths++;
    }

    public void RecordDamageTaken(string playerId, int damage)
    {
        GetOrCreatePlayer(playerId).DamageTaken += ClampAmount(damage);
    }

    public void Reset()
    {
        _players.Clear();
    }

    public LevelSummary BuildSummary(float elapsedSeconds)
    {
        var players = _players
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => pair.Value.ToSnapshot(pair.Key))
            .ToArray();

        return new LevelSummary(elapsedSeconds, players);
    }

    private MutablePlayerStats GetOrCreatePlayer(string playerId)
    {
        var normalizedPlayerId = LevelSummary.NormalizePlayerId(playerId);
        if (!_players.TryGetValue(normalizedPlayerId, out var player))
        {
            player = new MutablePlayerStats();
            _players.Add(normalizedPlayerId, player);
        }

        return player;
    }

    private static int ClampAmount(int amount)
    {
        return Math.Max(0, amount);
    }

    private sealed class MutablePlayerStats
    {
        public int EnemiesKilled { get; set; }

        public int EnemyDamage { get; set; }

        public int ValuablesExtracted { get; set; }

        public int ValueExtracted { get; set; }

        public int ValueLost { get; set; }

        public int Deaths { get; set; }

        public int DamageTaken { get; set; }

        public LevelSummaryPlayerStats ToSnapshot(string playerId)
        {
            return new LevelSummaryPlayerStats(
                playerId,
                EnemiesKilled,
                EnemyDamage,
                ValuablesExtracted,
                ValueExtracted,
                ValueLost,
                Deaths,
                DamageTaken);
        }
    }
}
