using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Spectator;

public sealed class SpectatorTargetCycler
{
    private readonly IReadOnlyList<string> _targets;
    private int _index;

    public SpectatorTargetCycler(IEnumerable<string> targets)
    {
        _targets = (targets ?? Array.Empty<string>())
            .Select(NormalizeTarget)
            .Where(target => target != "unknown")
            .ToArray();
    }

    public string Current => _targets.Count == 0 ? "unknown" : _targets[_index];

    public string Next()
    {
        if (_targets.Count == 0)
        {
            return Current;
        }

        _index = (_index + 1) % _targets.Count;
        return Current;
    }

    public string Previous()
    {
        if (_targets.Count == 0)
        {
            return Current;
        }

        _index = (_index - 1 + _targets.Count) % _targets.Count;
        return Current;
    }

    private static string NormalizeTarget(string target)
    {
        return string.IsNullOrWhiteSpace(target) ? "unknown" : target.Trim();
    }
}
