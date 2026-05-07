using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using REPOSuite.Core.LateJoin;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniLateJoin;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniLateJoinPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.latejoin";
    public const string PluginName = "InfiniLateJoin";
    public const string PluginVersion = "0.1.0";
    private const string LateJoinStateProperty = "InfiniLateJoinState";

    private static readonly HashSet<int> PlayersNeedingSync = new();
    private static readonly HashSet<int> PlayersJoinedLateThisScene = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _allowInTruck;
    private static ConfigEntry<bool>? _allowInShop;
    private static ConfigEntry<bool>? _allowInLevel;
    private static ConfigEntry<bool>? _allowInArena;
    private static ConfigEntry<bool>? _forceSceneSync;
    private static ConfigEntry<bool>? _spawnLateJoiners;
    private static ConfigEntry<bool>? _reviveLateJoiners;
    private static ConfigEntry<bool>? _emptyInventoryForLateJoiners;
    private static ConfigEntry<float>? _lateJoinSyncDelay;
    private static InfiniLateJoinPlugin? _instance;
    private static Harmony? _harmony;
    private static bool _shouldOpenAfterLevelStart;
    private static bool _lastLevelFailed;
    private static readonly AccessTools.FieldRef<RunManager, bool> GameOverRef =
        AccessTools.FieldRefAccess<RunManager, bool>("gameOver");

    private static readonly AccessTools.FieldRef<RunManager, int> SaveLevelRef =
        AccessTools.FieldRefAccess<RunManager, int>("saveLevel");

    private static readonly AccessTools.FieldRef<PlayerAvatar, bool> PlayerSpawnedRef =
        AccessTools.FieldRefAccess<PlayerAvatar, bool>("spawned");

    private static readonly AccessTools.FieldRef<PlayerAvatar, bool> PlayerIsDisabledRef =
        AccessTools.FieldRefAccess<PlayerAvatar, bool>("isDisabled");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> PlayerNameRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("playerName");

    private static float _nextPublishTime;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniLateJoin", "Enabled", true, "Enable multiplayer-compatible late join support.");
        _allowInTruck = Config.Bind("InfiniLateJoin", "AllowInTruck", true, "Allow joining while the team is in the truck/lobby level.");
        _allowInShop = Config.Bind("InfiniLateJoin", "AllowInShop", true, "Allow joining while the team is in shop levels.");
        _allowInLevel = Config.Bind("InfiniLateJoin", "AllowInLevel", true, "Allow joining while a normal level is in progress.");
        _allowInArena = Config.Bind("InfiniLateJoin", "AllowInArena", false, "Allow joining during arena levels.");
        _forceSceneSync = Config.Bind("InfiniLateJoin", "ForcePhotonSceneSync", true, "Force PhotonNetwork.AutomaticallySyncScene while joining multiplayer rooms.");
        _spawnLateJoiners = Config.Bind("InfiniLateJoin", "SpawnLateJoiners", true, "Ask LevelGenerator to run the game's verified PlayerSpawn flow after a late joiner finishes loading.");
        _reviveLateJoiners = Config.Bind("InfiniLateJoin", "ReviveLateJoiners", true, "Revive late joiners after spawn if the game marks them disabled.");
        _emptyInventoryForLateJoiners = Config.Bind("InfiniLateJoin", "EmptyInventoryForLateJoiners", true, "Force late joiners to start with empty inventory instead of replaying item state.");
        _lateJoinSyncDelay = Config.Bind("InfiniLateJoin", "LateJoinSyncDelay", 1f, new ConfigDescription("Delay after loading completion before host runs late-join spawn/sync.", new AcceptableValueRange<float>(0f, 10f)));

        _instance = this;
        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniLateJoinPlugin).Assembly);
        EnablePhotonSceneSync("Awake");
        InfiniCorePlugin.SharedLogger.Info(
            PluginName,
            $"Late join support enabled. Host manages room openness, publishes run state, and performs bounded spawn/sync for late joiners. {CreateInventoryPolicy().BuildStatusMessage()}");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void Update()
    {
        if (_enabled?.Value != true || Time.time < _nextPublishTime)
        {
            return;
        }

        _nextPublishTime = Time.time + 5f;

        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom is not null)
        {
            PublishHostState();
        }
        else
        {
            ReadHostState();
        }
    }

    internal static void EnablePhotonSceneSync(string reason)
    {
        if (_enabled?.Value != true || _forceSceneSync?.Value != true || PhotonNetwork.AutomaticallySyncScene)
        {
            return;
        }

        PhotonNetwork.AutomaticallySyncScene = true;
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Photon scene sync enabled from {reason}.");
    }

    internal static void HandleJoinedRoom()
    {
        EnablePhotonSceneSync("OnJoinedRoom");
        ReadHostState();
    }

    internal static void MarkLevelTransitionStarting()
    {
        if (_enabled?.Value != true || !PhotonNetwork.IsMasterClient)
        {
            return;
        }

        PlayersNeedingSync.Clear();
        PlayersJoinedLateThisScene.Clear();
        _shouldOpenAfterLevelStart = false;
        SetRoomOpen(false, "level transition");
    }

    internal static void HandleLevelChanged(bool levelFailed)
    {
        if (_enabled?.Value != true || !PhotonNetwork.IsMasterClient)
        {
            return;
        }

        _lastLevelFailed = levelFailed;
        _shouldOpenAfterLevelStart = CreateLobbyPolicy().ShouldOpenRoom(GetCurrentSceneKind(), levelFailed);
        PublishHostState();

        if (!_shouldOpenAfterLevelStart)
        {
            SetRoomOpen(false, "level changed; policy blocks late join");
        }
    }

    internal static void HandleGameDirectorStarted()
    {
        if (_enabled?.Value != true || !PhotonNetwork.IsMasterClient)
        {
            return;
        }

        PublishHostState();
        SetRoomOpen(_shouldOpenAfterLevelStart, "level start");
    }

    internal static void HandlePlayerLoadingCompleted(PlayerAvatar playerAvatar, PhotonMessageInfo info)
    {
        if (_enabled?.Value != true || !PhotonNetwork.IsMasterClient || playerAvatar is null || info.Sender is null || info.Sender.IsLocal)
        {
            return;
        }

        if (!PlayersJoinedLateThisScene.Contains(info.Sender.ActorNumber) && !IsActiveLateJoinScene())
        {
            return;
        }

        PlayersNeedingSync.Add(info.Sender.ActorNumber);
        PlayersJoinedLateThisScene.Add(info.Sender.ActorNumber);
        _instance?.StartCoroutine(SyncLateJoinerAfterDelay(playerAvatar, info.Sender));
    }

    internal static bool ShouldAllowSpawnCall(PlayerAvatar playerAvatar)
    {
        if (_enabled?.Value != true || playerAvatar is null)
        {
            return true;
        }

        if (PlayerSpawnedRef(playerAvatar))
        {
            return false;
        }

        return true;
    }

    private static IEnumerator SyncLateJoinerAfterDelay(PlayerAvatar playerAvatar, Player player)
    {
        var delay = Mathf.Max(0, _lateJoinSyncDelay?.Value ?? 1f);
        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        if (playerAvatar is null || player is null || !PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom?.Players.ContainsKey(player.ActorNumber) != true)
        {
            yield break;
        }

        if (_spawnLateJoiners?.Value == true && LevelGenerator.Instance is not null)
        {
            LevelGenerator.Instance.PlayerSpawn();
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Ran verified PlayerSpawn flow for late joiner {player.NickName}.");
        }

        if (_reviveLateJoiners?.Value == true && PlayerIsDisabledRef(playerAvatar))
        {
            playerAvatar.Revive(_revivedByTruck: true);
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Revived late joiner {GetPlayerName(playerAvatar)} after spawn sync.");
        }

        ClearLateJoinerInventory(playerAvatar);
        PublishHostState();
        PlayersNeedingSync.Remove(player.ActorNumber);
    }

    private static void ClearLateJoinerInventory(PlayerAvatar playerAvatar)
    {
        if (!CreateInventoryPolicy().ShouldClearInventory())
        {
            return;
        }

        var inventory = playerAvatar.GetComponentInChildren<Inventory>(includeInactive: true);
        if (inventory is null)
        {
            InfiniCorePlugin.SharedLogger.Warning(PluginName, $"Could not clear inventory for late joiner {GetPlayerName(playerAvatar)}; Inventory component was not found.");
            return;
        }

        inventory.ForceUnequip();
        var clearedSlots = 0;
        foreach (var spot in inventory.GetAllSpots())
        {
            if (spot is null || !spot.IsOccupied())
            {
                continue;
            }

            spot.UnequipItem();
            clearedSlots++;
        }

        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Late joiner {GetPlayerName(playerAvatar)} starts with empty inventory; cleared {clearedSlots} occupied slots.");
    }

    private static void PublishHostState()
    {
        if (PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        var runManager = RunManager.instance;
        var levelName = runManager?.levelCurrent?.name ?? "unknown";
        var sceneKind = GetCurrentSceneKind();
        var payload = runManager is null
            ? $"unknown|Unknown|0|False|-1|open={PhotonNetwork.CurrentRoom.IsOpen}|pending={PlayersNeedingSync.Count}"
            : $"{levelName}|{sceneKind}|{runManager.levelsCompleted}|{GameOverRef(runManager)}|{SaveLevelRef(runManager)}|open={PhotonNetwork.CurrentRoom.IsOpen}|pending={PlayersNeedingSync.Count}";
        PhotonNetwork.CurrentRoom.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { LateJoinStateProperty, payload } }, null, null);
    }

    private static void ReadHostState()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null ||
            !PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(LateJoinStateProperty, out var payload) ||
            payload is not string state)
        {
            return;
        }

        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Host late-join state: {state}.");
    }

    private static LateJoinLobbyPolicy CreateLobbyPolicy()
    {
        return new LateJoinLobbyPolicy(
            _allowInTruck?.Value == true,
            _allowInShop?.Value == true,
            _allowInLevel?.Value == true,
            _allowInArena?.Value == true);
    }

    private static LateJoinInventoryPolicy CreateInventoryPolicy()
    {
        return new LateJoinInventoryPolicy(_emptyInventoryForLateJoiners?.Value != false);
    }

    private static LateJoinSceneKind GetCurrentSceneKind()
    {
        if (RunManager.instance is null)
        {
            return LateJoinSceneKind.Unknown;
        }

        if (SemiFunc.RunIsLobbyMenu())
        {
            return LateJoinSceneKind.LobbyMenu;
        }

        if (SemiFunc.RunIsLobby())
        {
            return LateJoinSceneKind.Truck;
        }

        if (SemiFunc.RunIsShop())
        {
            return LateJoinSceneKind.Shop;
        }

        if (SemiFunc.RunIsArena())
        {
            return LateJoinSceneKind.Arena;
        }

        if (SemiFunc.RunIsLevel())
        {
            return LateJoinSceneKind.Level;
        }

        return LateJoinSceneKind.Unknown;
    }

    private static bool IsActiveLateJoinScene()
    {
        return CreateLobbyPolicy().ShouldOpenRoom(GetCurrentSceneKind(), _lastLevelFailed);
    }

    private static void SetRoomOpen(bool isOpen, string reason)
    {
        if (PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        if (PhotonNetwork.CurrentRoom.IsOpen == isOpen)
        {
            return;
        }

        PhotonNetwork.CurrentRoom.IsOpen = isOpen;
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Room open={isOpen} ({reason}).");
    }

    private static string GetPlayerName(PlayerAvatar playerAvatar)
    {
        var playerName = PlayerNameRef(playerAvatar);
        if (!string.IsNullOrWhiteSpace(playerName))
        {
            return playerName;
        }

        return playerAvatar.photonView?.Owner?.NickName ?? "unknown";
    }
}
