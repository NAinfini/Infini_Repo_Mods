using System;
using System.Text;

namespace REPOSuite.Core.EndScreen;

public static class LevelSummaryModalFormatter
{
    public static string FormatModalText(LevelSummary summary)
    {
        if (summary is null)
        {
            throw new ArgumentNullException(nameof(summary));
        }

        var builder = new StringBuilder();
        builder.AppendLine("Level Summary");
        builder.AppendLine($"Time: {FormatElapsedTime(summary.ElapsedSeconds)}");
        builder.AppendLine();

        if (summary.Players.Count == 0)
        {
            builder.AppendLine("No per-player stats recorded.");
            return builder.ToString();
        }

        foreach (var player in summary.Players)
        {
            builder.AppendLine(player.PlayerId);
            builder.AppendLine($"Enemy Damage: {player.EnemyDamage} dmg");
            builder.AppendLine($"Enemies Killed: {player.EnemiesKilled}");
            builder.AppendLine($"Valuables Extracted: {player.ValuablesExtracted}");
            builder.AppendLine($"Value Extracted: {player.ValueExtracted}");
            builder.AppendLine($"Value Lost: {player.ValueLost}");
            builder.AppendLine($"Deaths: {player.Deaths}");
            builder.AppendLine($"Damage Taken: {player.DamageTaken}");
            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static string FormatElapsedTime(float elapsedSeconds)
    {
        var totalSeconds = (int)Math.Floor(Math.Max(0, elapsedSeconds));
        var minutes = totalSeconds / 60;
        var seconds = totalSeconds % 60;
        return $"{minutes:00}:{seconds:00}";
    }
}
