using System;
using System.Collections.Generic;

namespace REPOSuite.Core.Configuration;

public static class SettingsModsButtonPlacementPolicy
{
    public static int FindInsertionIndex(IReadOnlyList<string> buttonLabels)
    {
        for (var i = 0; i < buttonLabels.Count; i++)
        {
            if (string.Equals(buttonLabels[i], "Back", StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return buttonLabels.Count;
    }
}
