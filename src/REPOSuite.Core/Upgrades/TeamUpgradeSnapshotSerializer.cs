using System;
using System.Linq;

namespace REPOSuite.Core.Upgrades;

public static class TeamUpgradeSnapshotSerializer
{
    public static string Serialize(TeamUpgradeSnapshot snapshot)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        return string.Join(
            "\n",
            snapshot.Levels.Select(level => $"{level.UpgradeKey}={level.Level}"));
    }

    public static TeamUpgradeSnapshot Deserialize(string serialized)
    {
        if (string.IsNullOrWhiteSpace(serialized))
        {
            return new TeamUpgradeSnapshot(Array.Empty<TeamUpgradeLevel>());
        }

        var levels = serialized
            .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseLine)
            .Where(level => level is not null)
            .Cast<TeamUpgradeLevel>();

        return new TeamUpgradeSnapshot(levels);
    }

    private static TeamUpgradeLevel? ParseLine(string line)
    {
        var separatorIndex = line.IndexOf('=');
        if (separatorIndex <= 0 || separatorIndex == line.Length - 1)
        {
            return null;
        }

        if (!int.TryParse(line.Substring(separatorIndex + 1), out var level))
        {
            return null;
        }

        return new TeamUpgradeLevel(line.Substring(0, separatorIndex), level);
    }
}
