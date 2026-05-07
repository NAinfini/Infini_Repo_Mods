using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Upgrades;

public sealed class TeamUpgradeSnapshot
{
    private readonly Dictionary<string, int> _levels;

    public TeamUpgradeSnapshot(IEnumerable<TeamUpgradeLevel> levels)
    {
        if (levels is null)
        {
            throw new ArgumentNullException(nameof(levels));
        }

        _levels = levels
            .GroupBy(level => level.UpgradeKey, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Max(level => level.Level),
                StringComparer.Ordinal);
    }

    public IReadOnlyList<TeamUpgradeLevel> Levels => _levels
        .OrderBy(pair => pair.Key, StringComparer.Ordinal)
        .Select(pair => new TeamUpgradeLevel(pair.Key, pair.Value))
        .ToArray();

    public int GetLevel(string upgradeKey)
    {
        return _levels.TryGetValue(TeamUpgradeState.NormalizeUpgradeKey(upgradeKey), out var level) ? level : 0;
    }
}
