using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace REPOSuite.Core.EndScreen;

public sealed class LevelSummaryScorecard
{
    private LevelSummaryScorecard(
        float elapsedSeconds,
        int playerCount,
        int totalValueExtracted,
        int totalValueLost,
        int totalKills,
        IReadOnlyList<LevelSummaryScorecardRow> rows)
    {
        ElapsedSeconds = Math.Max(0, elapsedSeconds);
        PlayerCount = Math.Max(0, playerCount);
        TotalValueExtracted = Math.Max(0, totalValueExtracted);
        TotalValueLost = Math.Max(0, totalValueLost);
        TotalKills = Math.Max(0, totalKills);
        Rows = rows ?? Array.Empty<LevelSummaryScorecardRow>();
    }

    public float ElapsedSeconds { get; }

    public int PlayerCount { get; }

    public int TotalValueExtracted { get; }

    public int TotalValueLost { get; }

    public int TotalKills { get; }

    public IReadOnlyList<LevelSummaryScorecardRow> Rows { get; }

    public string ElapsedText => FormatElapsedTime(ElapsedSeconds);

    public string PlayerCountText => PlayerCount.ToString(CultureInfo.InvariantCulture);

    public string TotalValueExtractedText => FormatCurrency(TotalValueExtracted);

    public string TotalValueLostText => FormatCurrency(TotalValueLost);

    public string TotalKillsText => TotalKills.ToString(CultureInfo.InvariantCulture);

    public static LevelSummaryScorecard Build(LevelSummary summary)
    {
        if (summary is null)
        {
            throw new ArgumentNullException(nameof(summary));
        }

        var rows = summary.Players
            .OrderByDescending(player => player.ValueExtracted)
            .ThenByDescending(player => player.EnemiesKilled)
            .ThenBy(player => player.PlayerId, StringComparer.Ordinal)
            .Select(player => new LevelSummaryScorecardRow(player))
            .ToArray();

        return new LevelSummaryScorecard(
            summary.ElapsedSeconds,
            summary.Players.Count,
            summary.Players.Sum(player => Math.Max(0, player.ValueExtracted)),
            summary.Players.Sum(player => Math.Max(0, player.ValueLost)),
            summary.Players.Sum(player => Math.Max(0, player.EnemiesKilled)),
            rows);
    }

    private static string FormatCurrency(int value)
    {
        return string.Concat("$", Math.Max(0, value).ToString("N0", CultureInfo.InvariantCulture));
    }

    private static string FormatElapsedTime(float elapsedSeconds)
    {
        var totalSeconds = (int)Math.Floor(Math.Max(0, elapsedSeconds));
        var minutes = totalSeconds / 60;
        var seconds = totalSeconds % 60;
        return $"{minutes:00}:{seconds:00}";
    }
}
