namespace REPOSuite.Core.EndScreen;

public sealed class LevelSummaryPlayerStats
{
    public LevelSummaryPlayerStats(
        string playerId,
        int enemiesKilled,
        int enemyDamage,
        int valuablesExtracted,
        int valueExtracted,
        int valueLost,
        int deaths,
        int damageTaken)
    {
        PlayerId = playerId;
        EnemiesKilled = enemiesKilled;
        EnemyDamage = enemyDamage;
        ValuablesExtracted = valuablesExtracted;
        ValueExtracted = valueExtracted;
        ValueLost = valueLost;
        Deaths = deaths;
        DamageTaken = damageTaken;
    }

    public string PlayerId { get; }

    public int EnemiesKilled { get; }

    public int EnemyDamage { get; }

    public int ValuablesExtracted { get; }

    public int ValueExtracted { get; }

    public int ValueLost { get; }

    public int Deaths { get; }

    public int DamageTaken { get; }
}
