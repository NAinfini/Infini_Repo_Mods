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
}
