using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Upgrades;

public sealed class TeamUpgradeState
{
    private static readonly Dictionary<string, string> UpgradeKeyAliases = new(StringComparer.Ordinal)
    {
        ["player-energy"] = "playerUpgradeStamina",
        ["player-extra-jump"] = "playerUpgradeExtraJump",
        ["player-grab-range"] = "playerUpgradeRange",
        ["player-grab-strength"] = "playerUpgradeStrength",
        ["player-health"] = "playerUpgradeHealth",
        ["player-sprint-speed"] = "playerUpgradeSpeed"
    };

    private readonly HashSet<string> _appliedEventIds = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _levels = new(StringComparer.Ordinal);

    public bool ApplyUpgrade(string upgradeKey, string eventId, int levels)
    {
        var normalizedEventId = NormalizeEventId(eventId);
        if (!_appliedEventIds.Add(normalizedEventId))
        {
            return false;
        }

        var normalizedUpgradeKey = NormalizeUpgradeKey(upgradeKey);
        var levelDelta = Math.Max(0, levels);
        _levels[normalizedUpgradeKey] = GetLevel(normalizedUpgradeKey) + levelDelta;
        return true;
    }

    public int GetLevel(string upgradeKey)
    {
        return _levels.TryGetValue(NormalizeUpgradeKey(upgradeKey), out var level) ? level : 0;
    }

    public void MergeFromHost(TeamUpgradeSnapshot snapshot)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        foreach (var level in snapshot.Levels)
        {
            _levels[level.UpgradeKey] = Math.Max(GetLevel(level.UpgradeKey), level.Level);
        }
    }

    public TeamUpgradeSnapshot CreateSnapshot()
    {
        return new TeamUpgradeSnapshot(_levels
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => new TeamUpgradeLevel(pair.Key, pair.Value)));
    }

    public string CreateSummary()
    {
        var snapshot = CreateSnapshot();
        if (snapshot.Levels.Count == 0)
        {
            return "none";
        }

        return string.Join(", ", snapshot.Levels.Select(level => $"{level.UpgradeKey}:{level.Level}"));
    }

    public static string NormalizeUpgradeKey(string upgradeKey)
    {
        var normalized = string.IsNullOrWhiteSpace(upgradeKey) ? "unknown" : upgradeKey.Trim();
        return UpgradeKeyAliases.TryGetValue(normalized, out var canonical) ? canonical : normalized;
    }

    private static string NormalizeEventId(string eventId)
    {
        return string.IsNullOrWhiteSpace(eventId) ? Guid.NewGuid().ToString("N") : eventId.Trim();
    }
}
