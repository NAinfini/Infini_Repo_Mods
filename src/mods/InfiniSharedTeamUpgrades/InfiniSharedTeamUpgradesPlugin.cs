using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using REPOSuite.Core.Upgrades;

namespace InfiniSharedTeamUpgrades;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSharedTeamUpgradesPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.sharedteamupgrades";
    public const string PluginName = "InfiniSharedTeamUpgrades";
    public const string PluginVersion = "0.1.0";
    private const string UpgradeSnapshotProperty = "InfiniTeamUpgrades";

    private static readonly TeamUpgradeState State = new();
    private static readonly AccessTools.FieldRef<StatsManager, SortedDictionary<string, Dictionary<string, int>>> StatsDictionariesRef =
        AccessTools.FieldRefAccess<StatsManager, SortedDictionary<string, Dictionary<string, int>>>("dictionaryOfDictionaries");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> PlayerSteamIdRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("steamID");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> PlayerNameRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("playerName");

    private static readonly Dictionary<string, string> VanillaUpgradeCommands = new(StringComparer.Ordinal)
    {
        ["playerUpgradeCrouchRest"] = "CrouchRest",
        ["playerUpgradeDeathHeadBattery"] = "DeathHeadBattery",
        ["playerUpgradeExtraJump"] = "ExtraJump",
        ["playerUpgradeHealth"] = "Health",
        ["playerUpgradeLaunch"] = "Launch",
        ["playerUpgradeMapPlayerCount"] = "MapPlayerCount",
        ["playerUpgradeRange"] = "Range",
        ["playerUpgradeSpeed"] = "Speed",
        ["playerUpgradeStamina"] = "Stamina",
        ["playerUpgradeStrength"] = "Strength",
        ["playerUpgradeThrow"] = "Throw",
        ["playerUpgradeTumbleClimb"] = "TumbleClimb",
        ["playerUpgradeTumbleWings"] = "TumbleWings"
    };

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _shareVanillaUpgrades;
    private static ConfigEntry<bool>? _syncLateJoinerUpgrades;
    private static InfiniSharedTeamUpgradesPlugin? _instance;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSharedTeamUpgrades", "Enabled", true, "Track team upgrade state for sharing and late-join sync.");
        _shareVanillaUpgrades = Config.Bind("InfiniSharedTeamUpgrades", "ShareVanillaUpgrades", true, "Apply vanilla player upgrade purchases to other players through the game's verified TesterUpgradeCommandRPC.");
        _syncLateJoinerUpgrades = Config.Bind("InfiniSharedTeamUpgrades", "SyncLateJoinerUpgrades", true, "Bring late joiners up to the team's highest vanilla upgrade levels when their PlayerAvatar starts.");

        _instance = this;
        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSharedTeamUpgradesPlugin).Assembly);
        TryMergeHostSnapshot();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Known upgrades: {State.CreateSummary()}.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    internal static void RecordUpgrade(string upgradeKey, object upgradeInstance)
    {
        if (_enabled?.Value != true || upgradeInstance is null)
        {
            return;
        }

        RecordUpgrade(upgradeKey, $"{upgradeKey}:{upgradeInstance.GetHashCode()}");
    }

    internal static void RecordUpgrade(string upgradeKey, string eventId)
    {
        if (_enabled?.Value != true || string.IsNullOrWhiteSpace(eventId))
        {
            return;
        }

        if (!State.ApplyUpgrade(upgradeKey, eventId, levels: 1))
        {
            return;
        }

        PublishSnapshot();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Recorded team upgrade {upgradeKey} level {State.GetLevel(upgradeKey)}. Snapshot: {State.CreateSummary()}.");
    }

    private static void TryMergeHostSnapshot()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null)
        {
            return;
        }

        if (!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(UpgradeSnapshotProperty, out var serialized) || serialized is not string snapshotText)
        {
            return;
        }

        State.MergeFromHost(TeamUpgradeSnapshotSerializer.Deserialize(snapshotText));
    }

    private static void PublishSnapshot()
    {
        if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        var properties = new ExitGames.Client.Photon.Hashtable
        {
            { UpgradeSnapshotProperty, TeamUpgradeSnapshotSerializer.Serialize(State.CreateSnapshot()) }
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(properties, null, null);
    }

    internal static Dictionary<string, int> CaptureTeamUpgradeMaximums()
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        if (_enabled?.Value != true || _shareVanillaUpgrades?.Value != true || !IsHostOrSingleplayer())
        {
            return result;
        }

        foreach (var pair in GetUpgradeDictionaries())
        {
            result[pair.Key] = GetMaxLevel(pair.Value);
        }

        return result;
    }

    internal static void SyncNewUpgradeDiffs(Dictionary<string, int> before)
    {
        if (_enabled?.Value != true || _shareVanillaUpgrades?.Value != true || !IsHostOrSingleplayer() || before.Count == 0)
        {
            return;
        }

        foreach (var pair in GetUpgradeDictionaries())
        {
            var oldMax = before.TryGetValue(pair.Key, out var value) ? value : 0;
            var newMax = GetMaxLevel(pair.Value);
            var diff = newMax - oldMax;
            if (diff <= 0)
            {
                continue;
            }

            ApplyTeamLevel(pair.Key, newMax);
            RecordUpgrade(pair.Key, $"team:{pair.Key}:{newMax}");
        }
    }

    internal static void SyncLateJoiner(PlayerAvatar playerAvatar)
    {
        if (_instance is null || _enabled?.Value != true || _syncLateJoinerUpgrades?.Value != true || playerAvatar is null || !IsHostOrSingleplayer())
        {
            return;
        }

        _instance.StartCoroutine(SyncLateJoinerAfterSteamId(playerAvatar));
    }

    private static IEnumerator SyncLateJoinerAfterSteamId(PlayerAvatar playerAvatar)
    {
        var waited = 0f;
        while (playerAvatar != null && string.IsNullOrWhiteSpace(PlayerSteamIdRef(playerAvatar)) && waited < 10f)
        {
            yield return new WaitForSeconds(0.5f);
            waited += 0.5f;
        }

        if (playerAvatar is null || string.IsNullOrWhiteSpace(PlayerSteamIdRef(playerAvatar)))
        {
            InfiniCorePlugin.SharedLogger.Warning(PluginName, "Skipped late-join upgrade sync because the player's SteamID was not ready.");
            yield break;
        }

        var steamId = PlayerSteamIdRef(playerAvatar);
        foreach (var pair in GetUpgradeDictionaries())
        {
            ApplyPlayerToTeamLevel(pair.Key, pair.Value, steamId);
        }
    }

    private static void ApplyTeamLevel(string dictionaryKey, int targetLevel)
    {
        if (!VanillaUpgradeCommands.TryGetValue(dictionaryKey, out var command) || targetLevel <= 0)
        {
            return;
        }

        foreach (var player in SemiFunc.PlayerGetAll())
        {
            if (player is null || string.IsNullOrWhiteSpace(PlayerSteamIdRef(player)))
            {
                continue;
            }

            var steamId = PlayerSteamIdRef(player);
            var currentLevel = GetCurrentLevel(dictionaryKey, steamId);
            var diff = targetLevel - currentLevel;
            if (diff <= 0)
            {
                continue;
            }

            SendUpgradeCommand(steamId, command, diff);
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Synced {dictionaryKey} +{diff} to {PlayerNameRef(player)}.");
        }
    }

    private static void ApplyPlayerToTeamLevel(string dictionaryKey, Dictionary<string, int> levels, string steamId)
    {
        if (!VanillaUpgradeCommands.TryGetValue(dictionaryKey, out var command))
        {
            return;
        }

        var targetLevel = GetMaxLevel(levels);
        var currentLevel = levels.TryGetValue(steamId, out var current) ? current : 0;
        var diff = targetLevel - currentLevel;
        if (diff <= 0)
        {
            return;
        }

        SendUpgradeCommand(steamId, command, diff);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Late-join synced {dictionaryKey} +{diff} to {steamId}.");
    }

    private static void SendUpgradeCommand(string steamId, string command, int amount)
    {
        if (PunManager.instance is null)
        {
            InfiniCorePlugin.SharedLogger.Error(PluginName, $"Cannot sync upgrade {command}; PunManager.instance is null.");
            return;
        }

        var photonView = PunManager.instance.GetComponent<PhotonView>();
        if (photonView is null)
        {
            InfiniCorePlugin.SharedLogger.Error(PluginName, $"Cannot sync upgrade {command}; PunManager PhotonView is missing.");
            return;
        }

        photonView.RPC("TesterUpgradeCommandRPC", RpcTarget.All, steamId, command, amount);
    }

    private static IEnumerable<KeyValuePair<string, Dictionary<string, int>>> GetUpgradeDictionaries()
    {
        if (StatsManager.instance is null)
        {
            yield break;
        }

        foreach (var pair in StatsDictionariesRef(StatsManager.instance))
        {
            if (VanillaUpgradeCommands.ContainsKey(pair.Key))
            {
                yield return pair;
            }
        }
    }

    private static int GetMaxLevel(Dictionary<string, int> levels)
    {
        var max = 0;
        foreach (var level in levels.Values)
        {
            max = Math.Max(max, level);
        }

        return max;
    }

    private static int GetCurrentLevel(string dictionaryKey, string steamId)
    {
        return StatsManager.instance is not null
            && StatsDictionariesRef(StatsManager.instance).TryGetValue(dictionaryKey, out var levels)
            && levels.TryGetValue(steamId, out var level)
            ? level
            : 0;
    }

    private static bool IsHostOrSingleplayer()
    {
        return !GameManager.Multiplayer() || PhotonNetwork.IsMasterClient;
    }
}
