using System;

namespace REPOSuite.Core.Configuration;

public static class SettingsModsButtonPolicy
{
    public const string ModsButtonName = "Infini Mods Button";
    public const string ModsButtonText = "Mods";

    public static bool IsModsButton(string? objectName, string? buttonText)
    {
        var safeObjectName = objectName ?? string.Empty;
        var safeButtonText = buttonText ?? string.Empty;
        if (string.IsNullOrWhiteSpace(safeObjectName) ||
            string.IsNullOrWhiteSpace(safeButtonText))
        {
            return false;
        }

        return safeObjectName.StartsWith(ModsButtonName, StringComparison.Ordinal) &&
            string.Equals(safeButtonText, ModsButtonText, StringComparison.Ordinal);
    }
}
