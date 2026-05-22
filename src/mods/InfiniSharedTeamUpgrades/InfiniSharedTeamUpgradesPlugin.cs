using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace InfiniSharedTeamUpgrades;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSharedTeamUpgradesPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.sharedteamupgrades";
    public const string PluginName = "InfiniSharedTeamUpgrades";
    public const string PluginVersion = "0.2.0";

    internal static InfiniLog Log { get; private set; } = null!;
    internal static InfiniSharedTeamUpgradesPlugin? Instance { get; private set; }

    private const byte ShareNotifyEventCode = 77;
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _showShareNotification;
    private static bool _callbackRegistered;
    private static readonly PlayerJoinCallback JoinCallback = new();
    private static readonly ShareNotifyEventCallback NotifyEventCb = new();

    internal static bool IsEnabled => _enabled?.Value == true;
    internal static bool ShowShareNotification => _showShareNotification?.Value == true;

    private void Awake()
    {
        Instance = this;
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("InfiniSharedTeamUpgrades", "Enabled", true,
            "Share upgrades across the team when one player buys. Host-only: only the host needs this mod installed.");
        _showShareNotification = Config.Bind("InfiniSharedTeamUpgrades", "ShowShareNotification", true,
            "Show a brief HUD notification when receiving a shared upgrade from a teammate.");

        Log.Config("Enabled", _enabled.Value);
        Log.Config("ShowShareNotification", _showShareNotification.Value);

        new Harmony(PluginGuid).PatchAll(typeof(InfiniSharedTeamUpgradesPlugin).Assembly);
        InfiniRuntimeHost.RegisterUpdate(EnsureCallbackRegistered);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    private static void EnsureCallbackRegistered()
    {
        if (PhotonNetwork.NetworkingClient == null)
        {
            _callbackRegistered = false;
            return;
        }
        if (_callbackRegistered) return;
        PhotonNetwork.AddCallbackTarget(JoinCallback);
        PhotonNetwork.AddCallbackTarget(NotifyEventCb);
        _callbackRegistered = true;
        Log.Debug("Photon callbacks registered (player-join + share-notify)");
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

    private static string? GetUpgradeSuffix(string upgradeKey)
    {
        const string prefix = "playerUpgrade";
        if (!upgradeKey.StartsWith(prefix, StringComparison.Ordinal)) return null;
        return upgradeKey.Substring(prefix.Length);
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

            var suffix = GetUpgradeSuffix(kvp.Key);
            Log.Info($"Upgrade detected: {kvp.Key} {preLevel}->{newLevel} by {buyerSteamId}");

            foreach (var player in allPlayers)
            {
                if (player == null) continue;
                var steamId = SemiFunc.PlayerGetSteamID(player);
                if (string.IsNullOrEmpty(steamId) || steamId == buyerSteamId) continue;

                var playerLevel = kvp.Value.TryGetValue(steamId, out var pl) ? pl : 0;
                if (playerLevel >= newLevel) continue;

                var playerDiff = newLevel - playerLevel;

                if (PhotonNetwork.InRoom && suffix != null)
                {
                    punView.RPC("TesterUpgradeCommandRPC", RpcTarget.All, steamId, suffix, playerDiff);
                    SendShareNotification(steamId, suffix, playerDiff);
                }
                else if (PhotonNetwork.InRoom)
                {
                    punView.RPC("UpdateStatRPC", RpcTarget.All, kvp.Key, steamId, newLevel);
                }
                else
                {
                    kvp.Value[steamId] = newLevel;
                }

                Log.Info($"Synced {kvp.Key}={newLevel} to {steamId} (diff={playerDiff})");
            }
        }
    }

    private static void SendShareNotification(string recipientSteamId, string upgradeSuffix, int levels)
    {
        if (!ShowShareNotification) return;
        if (!PhotonNetwork.InRoom) return;

        var data = new object[] { recipientSteamId, upgradeSuffix, levels };
        PhotonNetwork.RaiseEvent(
            ShareNotifyEventCode,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.All },
            SendOptions.SendReliable);
    }

    private static void HandleShareNotifyEvent(EventData photonEvent)
    {
        if (photonEvent.Code != ShareNotifyEventCode) return;
        if (photonEvent.CustomData is not object[] data || data.Length < 3) return;
        if (data[0] is not string recipientSteamId || data[1] is not string upgradeSuffix || data[2] is not int levels) return;

        var localSteamId = GetLocalPlayerSteamId();
        if (string.IsNullOrEmpty(localSteamId) || localSteamId != recipientSteamId) return;

        ShareNotificationDisplay.Show(upgradeSuffix, levels);
    }

    private static string? GetLocalPlayerSteamId()
    {
        try
        {
            var allPlayers = SemiFunc.PlayerGetAll();
            if (allPlayers == null) return null;

            foreach (var player in allPlayers)
            {
                if (player == null) continue;
                var pv = player.GetComponent<PhotonView>();
                if (pv != null && pv.IsMine)
                    return SemiFunc.PlayerGetSteamID(player);
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    internal static void SyncUpgradesToNewPlayer(Player newPlayer)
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

        string? newPlayerSteamId = null;
        foreach (var player in allPlayers)
        {
            if (player == null) continue;
            var photonView = player.GetComponent<PhotonView>();
            if (photonView != null && photonView.Owner == newPlayer)
            {
                newPlayerSteamId = SemiFunc.PlayerGetSteamID(player);
                break;
            }
        }

        if (string.IsNullOrEmpty(newPlayerSteamId))
        {
            Log.Info($"Avatar not yet spawned for actorNr={newPlayer.ActorNumber}, scheduling retry...");
            if (Instance != null)
                Instance.StartCoroutine(RetrySyncCoroutine(newPlayer));
            return;
        }

        DoSyncToPlayer(newPlayerSteamId!, dod, punView, newPlayer.ActorNumber);
    }

    private static IEnumerator RetrySyncCoroutine(Player newPlayer)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            yield return new WaitForSeconds(2f);

            if (!IsEnabled || !SemiFunc.IsMasterClientOrSingleplayer()) yield break;
            if (PunManager.instance == null) yield break;

            var dod = GetDictionaryOfDictionaries();
            if (dod == null) yield break;

            var punView = PunManager.instance.GetComponent<PhotonView>();
            if (punView == null) yield break;

            var allPlayers = SemiFunc.PlayerGetAll();
            if (allPlayers == null) continue;

            string? steamId = null;
            foreach (var player in allPlayers)
            {
                if (player == null) continue;
                var photonView = player.GetComponent<PhotonView>();
                if (photonView != null && photonView.Owner == newPlayer)
                {
                    steamId = SemiFunc.PlayerGetSteamID(player);
                    break;
                }
            }

            if (!string.IsNullOrEmpty(steamId))
            {
                DoSyncToPlayer(steamId!, dod, punView, newPlayer.ActorNumber);
                yield break;
            }
        }

        Log.Warn($"Failed to resolve avatar for actorNr={newPlayer.ActorNumber} after 5 retries");
    }

    private static void DoSyncToPlayer(string steamId, Dictionary<string, Dictionary<string, int>> dod, PhotonView punView, int actorNumber)
    {
        var syncToNewPlayer = 0;
        var syncFromNewPlayer = 0;

        foreach (var kvp in dod)
        {
            if (!kvp.Key.StartsWith("playerUpgrade", StringComparison.Ordinal)) continue;
            if (kvp.Value == null) continue;

            var maxLevel = 0;
            foreach (var entry in kvp.Value)
            {
                if (entry.Value > maxLevel) maxLevel = entry.Value;
            }

            var newPlayerLevel = kvp.Value.TryGetValue(steamId, out var npl) ? npl : 0;
            var suffix = GetUpgradeSuffix(kvp.Key);

            if (maxLevel > 0 && newPlayerLevel < maxLevel)
            {
                var difference = maxLevel - newPlayerLevel;
                if (PhotonNetwork.InRoom && suffix != null)
                {
                    punView.RPC("TesterUpgradeCommandRPC", RpcTarget.All, steamId, suffix, difference);
                    SendShareNotification(steamId, suffix, difference);
                }
                else if (PhotonNetwork.InRoom)
                    punView.RPC("UpdateStatRPC", RpcTarget.All, kvp.Key, steamId, maxLevel);
                else
                    kvp.Value[steamId] = maxLevel;
                syncToNewPlayer++;
            }

            if (newPlayerLevel > maxLevel)
            {
                var allPlayers = SemiFunc.PlayerGetAll();
                if (allPlayers == null) continue;

                foreach (var player in allPlayers)
                {
                    if (player == null) continue;
                    var otherSteamId = SemiFunc.PlayerGetSteamID(player);
                    if (string.IsNullOrEmpty(otherSteamId) || otherSteamId == steamId) continue;

                    var otherLevel = kvp.Value.TryGetValue(otherSteamId, out var ol) ? ol : 0;
                    if (otherLevel >= newPlayerLevel) continue;

                    var diff = newPlayerLevel - otherLevel;
                    if (PhotonNetwork.InRoom && suffix != null)
                    {
                        punView.RPC("TesterUpgradeCommandRPC", RpcTarget.All, otherSteamId, suffix, diff);
                        SendShareNotification(otherSteamId, suffix, diff);
                    }
                    else if (PhotonNetwork.InRoom)
                        punView.RPC("UpdateStatRPC", RpcTarget.All, kvp.Key, otherSteamId, newPlayerLevel);
                    else
                        kvp.Value[otherSteamId] = newPlayerLevel;
                    syncFromNewPlayer++;
                }
            }
        }

        if (syncToNewPlayer > 0)
            Log.Info($"Synced {syncToNewPlayer} upgrade(s) TO new player (actorNr={actorNumber})");
        if (syncFromNewPlayer > 0)
            Log.Info($"Synced {syncFromNewPlayer} upgrade(s) FROM new player to team (actorNr={actorNumber})");
    }

    private sealed class PlayerJoinCallback : IInRoomCallbacks
    {
        public void OnPlayerEnteredRoom(Player newPlayer)
        {
            try
            {
                if (!IsEnabled) return;
                if (!SemiFunc.IsMasterClientOrSingleplayer()) return;
                Log.Info($"Player joined: actorNr={newPlayer.ActorNumber}, syncing team upgrades...");
                SyncUpgradesToNewPlayer(newPlayer);
            }
            catch (Exception ex)
            {
                Log.Error("OnPlayerEnteredRoom sync failed", ex);
            }
        }

        public void OnPlayerLeftRoom(Player otherPlayer) { }
        public void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable propertiesThatChanged) { }
        public void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps) { }
        public void OnMasterClientSwitched(Player newMasterClient) { }
    }

    private sealed class ShareNotifyEventCallback : IOnEventCallback
    {
        public void OnEvent(EventData photonEvent)
        {
            try { HandleShareNotifyEvent(photonEvent); }
            catch (Exception ex) { Log.Error("ShareNotifyEvent callback failed", ex); }
        }
    }
}
