using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Configuration;

public static class ConfigVisibilityPolicy
{
    private static readonly HashSet<string> HiddenTags = new(StringComparer.Ordinal)
    {
        "HideFromInfiniConfig",
        "HideREPOConfig",
        "HideFromREPOConfig"
    };

    public static bool IsHidden(IEnumerable<object?>? tags)
    {
        return tags is not null && tags.Any(tag => tag is not null && HiddenTags.Contains(tag.ToString() ?? string.Empty));
    }
}
