using System;

namespace REPOSuite.Core.MorePlayers;

public sealed class MorePlayersPolicy
{
    public MorePlayersPolicy(bool isEnabled, int configuredMaxPlayers, int hardLimit)
    {
        IsEnabled = isEnabled;
        ConfiguredMaxPlayers = Math.Max(1, configuredMaxPlayers);
        HardLimit = Math.Max(1, hardLimit);
    }

    public bool IsEnabled { get; }

    public int ConfiguredMaxPlayers { get; }

    public int HardLimit { get; }

    public int ResolveMaxPlayers(int originalMaxPlayers)
    {
        if (!IsEnabled)
        {
            return Math.Max(1, originalMaxPlayers);
        }

        return Math.Min(ConfiguredMaxPlayers, HardLimit);
    }

    public string BuildCompatibilityMessage()
    {
        return $"Everyone in the lobby should install the same More Players mod when using a {ResolveMaxPlayers(ConfiguredMaxPlayers)} player cap.";
    }

    public string BuildLobbyCountText(int currentPlayers, int originalMaxPlayers)
    {
        return $"{Math.Max(0, currentPlayers)} / {ResolveMaxPlayers(originalMaxPlayers)}";
    }

    public bool ShouldUseNativeSetMaxPlayers(int currentMaxPlayers, int originalMaxPlayers)
    {
        return IsEnabled && Math.Max(1, currentMaxPlayers) != ResolveMaxPlayers(originalMaxPlayers);
    }

    public string BuildLobbyRoomNameWithCount(string roomName, string countText)
    {
        var baseName = roomName ?? string.Empty;
        var suffixStart = baseName.LastIndexOf(" (", StringComparison.Ordinal);
        if (suffixStart >= 0 && baseName.EndsWith(")", StringComparison.Ordinal))
        {
            var suffix = baseName.Substring(suffixStart + 2, baseName.Length - suffixStart - 3);
            if (IsLobbyCountSuffix(suffix))
            {
                baseName = baseName.Substring(0, suffixStart);
            }
        }

        return $"{baseName} ({countText})";
    }

    public bool ShouldInvokeLobbyConfirmationDirectly(string? buttonName, string? buttonText, string? menuPageName)
    {
        return false;
    }

    public bool ShouldInvokeServerSelectionDirectly(string? serverElementName)
    {
        return false;
    }

    public static bool ShouldPatchNetworkRoomFlow(bool patchNetworkRoomFlow)
    {
        return patchNetworkRoomFlow;
    }

    private static bool IsLobbyCountSuffix(string suffix)
    {
        var separatorIndex = suffix.IndexOf('/');
        if (separatorIndex < 0)
        {
            return false;
        }

        var left = suffix.Substring(0, separatorIndex).Trim();
        var right = suffix.Substring(separatorIndex + 1).Trim();
        return int.TryParse(left, out _) && int.TryParse(right, out _);
    }

}
