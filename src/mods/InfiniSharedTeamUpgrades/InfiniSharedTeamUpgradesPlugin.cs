using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;

namespace InfiniSharedTeamUpgrades;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSharedTeamUpgradesPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.sharedteamupgrades";
    public const string PluginName = "InfiniSharedTeamUpgrades";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static ConfigEntry<bool>? _enabled;

    internal static bool IsEnabled => _enabled?.Value == true;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);
        _enabled = Config.Bind("InfiniSharedTeamUpgrades", "Enabled", true,
            "Share upgrades across the team when one player buys.");

        Log.Config("Enabled", _enabled.Value);
        new Harmony(PluginGuid).PatchAll(typeof(InfiniSharedTeamUpgradesPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    private static Dictionary<string, Dictionary<string, int>>? GetDictionaryOfDictionaries()
    {
        if (StatsManager.instance == null) return null;
        return SafeAccessTools.GetFieldSafe<StatsManager, Dictionary<string, Dictionary<string, int>>>(
            StatsManager.instance, "dictionaryOfDictionaries");
    }

    internal static Dictionary<string, int>? SnapshotUpgradeLevels(string buyerSteamId)
    {
        if (!IsEnabled) return null;
        var dod = GetDictionaryOfDictionaries();
        if (dod == null) return null;

        var snapshot = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var kvp in dod)
        {
            if (!kvp.Key.StartsWith("playerUpgrade", StringComparison.Ordinal)) continue;
            if (kvp.Value != null && kvp.Value.TryGetValue(buyerSteamId, out var level))
                snapshot[kvp.Key] = level;
            else
                snapshot[kvp.Key] = 0;
        }
        return snapshot;
    }

    internal static void ApplyTeamUpgrade(string buyerSteamId, Dictionary<string, int> preSnapshot)
    {
        if (!IsEnabled) return;
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return;
        if (PunManager.instance == null) return;

        var dod = GetDictionaryOfDictionaries();
        if (dod == null) return;

        var punView = PunManager.instance.GetComponent<PhotonView>();
        if (punView == null) return;

        var allPlayers = SemiFunc.PlayerGetAll();
        if (allPlayers == null || allPlayers.Count == 0) return;

        foreach (var kvp in dod)
        {
            if (!kvp.Key.StartsWith("playerUpgrade", StringComparison.Ordinal)) continue;
            if (kvp.Value == null) continue;

            var preLevel = preSnapshot.TryGetValue(kvp.Key, out var pre) ? pre : 0;
            var newLevel = kvp.Value.TryGetValue(buyerSteamId, out var cur) ? cur : 0;
            if (newLevel <= preLevel) continue;

            Log.Info($"Upgrade detected: {kvp.Key} {preLevel}->{newLevel} by {buyerSteamId}");

            foreach (var player in allPlayers)
            {
                if (player == null) continue;
                var steamId = SemiFunc.PlayerGetSteamID(player);
                if (string.IsNullOrEmpty(steamId) || steamId == buyerSteamId) continue;

                var playerLevel = kvp.Value.TryGetValue(steamId, out var pl) ? pl : 0;
                if (playerLevel >= newLevel) continue;

                if (PhotonNetwork.InRoom)
                {
                    punView.RPC("UpdateStatRPC", RpcTarget.All, kvp.Key, steamId, newLevel);
                }
                else
                {
                    kvp.Value[steamId] = newLevel;
                }

                Log.Info($"Synced {kvp.Key}={newLevel} to {steamId}");
            }
        }
    }
}
