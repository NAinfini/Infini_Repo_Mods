using System;
using System.Globalization;

namespace REPOSuite.Core.EndScreen;

public sealed class LevelSummaryScorecardRow
{
    public LevelSummaryScorecardRow(LevelSummaryPlayerStats player)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        PlayerId = player.PlayerId;
        EnemiesKilled = Math.Max(0, player.EnemiesKilled);
        EnemyDamage = Math.Max(0, player.EnemyDamage);
        ValuablesExtracted = Math.Max(0, player.ValuablesExtracted);
        ValueExtracted = Math.Max(0, player.ValueExtracted);
        ValueLost = Math.Max(0, player.ValueLost);
        Deaths = Math.Max(0, player.Deaths);
        DamageTaken = Math.Max(0, player.DamageTaken);
    }

    public string PlayerId { get; }

    public int EnemiesKilled { get; }

    public int EnemyDamage { get; }

    public int ValuablesExtracted { get; }

    public int ValueExtracted { get; }

    public int ValueLost { get; }

    public int Deaths { get; }

    public int DamageTaken { get; }

    public string ValueExtractedText => FormatCurrency(ValueExtracted);

    public string ValueLostText => FormatCurrency(ValueLost);

    public string KillsText => EnemiesKilled.ToString(CultureInfo.InvariantCulture);

    public string DamageText => EnemyDamage.ToString("N0", CultureInfo.InvariantCulture);

    public string TakenText => DamageTaken.ToString("N0", CultureInfo.InvariantCulture);

    private static string FormatCurrency(int value)
    {
        return string.Concat("$", Math.Max(0, value).ToString("N0", CultureInfo.InvariantCulture));
    }
}
