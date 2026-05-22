using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;

namespace InfiniShopImprovements;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniShopImprovementsPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.shopimprovements";
    public const string PluginName = "InfiniShopImprovements";
    public const string PluginVersion = "0.1.0";
    private const byte ShopHistoryEventCode = 73;
    private const string ShopHistoryProperty = "InfiniShopHistory";

    private static readonly AccessTools.FieldRef<ItemAttributes, Item>? ItemRef =
        SafeAccessTools.SafeFieldRef<ItemAttributes, Item>("item");

    // Inline ShopPurchaseHistory
    private static readonly Dictionary<string, int> PurchaseCounts = new(StringComparer.Ordinal);

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _itemStockOverride;
    private static ConfigEntry<int>? _upgradeStockOverride;
    private static ConfigEntry<int>? _healthPackStockOverride;
    private static ConfigEntry<float>? _upgradePriceMultiplier;
    private static ConfigEntry<bool>? _syncPurchaseHistory;
    private static ConfigEntry<bool>? _showShopSummary;
    internal static InfiniLog Log { get; private set; } = null!;
    private static bool _loggedStockApplied;
    private static InfiniHud.HudPanel? _summaryPanel;
    private static TextMeshProUGUI? _summaryTitle;
    private static TextMeshProUGUI? _summaryTotal;
    private static TextMeshProUGUI? _summaryItems;
    private static readonly IOnEventCallback EventCallback = new ShopHistoryEventCallback();

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("InfiniShopImprovements", "Enabled", true, "Enable configurable shop stock and purchase tracking.");
        _itemStockOverride = Config.Bind("InfiniShopImprovements", "ItemStockOverride", 0, new ConfigDescription("Override general shop item stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _upgradeStockOverride = Config.Bind("InfiniShopImprovements", "UpgradeStockOverride", 0, new ConfigDescription("Override shop upgrade stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _healthPackStockOverride = Config.Bind("InfiniShopImprovements", "HealthPackStockOverride", 0, new ConfigDescription("Override shop health pack stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _upgradePriceMultiplier = Config.Bind("InfiniShopImprovements", "UpgradePriceMultiplier", 1f, new ConfigDescription("Multiplier applied to upgrade shop prices.", new AcceptableValueRange<float>(0f, 10f)));
        _syncPurchaseHistory = Config.Bind("InfiniShopImprovements", "SyncPurchaseHistory", true, "Sync compact purchase-history diagnostics through Photon events and room properties.");
        _showShopSummary = Config.Bind("InfiniShopImprovements", "ShowShopSummary", true, "Show a compact team purchase summary while the shop is active.");

        Log.Config("Enabled", _enabled.Value);
        Log.Config("ItemStockOverride", _itemStockOverride.Value);
        Log.Config("UpgradeStockOverride", _upgradeStockOverride.Value);
        Log.Config("HealthPackStockOverride", _healthPackStockOverride.Value);
        Log.Config("UpgradePriceMultiplier", _upgradePriceMultiplier.Value);
        Log.Config("SyncPurchaseHistory", _syncPurchaseHistory.Value);
        Log.Config("ShowShopSummary", _showShopSummary.Value);

        try
        {
            new Harmony(PluginGuid).PatchAll(typeof(InfiniShopImprovementsPlugin).Assembly);
        }
        catch (Exception ex)
        {
            Log.Error("Harmony PatchAll failed", ex);
        }

        InfiniRuntimeHost.RegisterUpdate(UpdateSummaryPanel);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    private static bool _photonCallbackRegistered;

    private static void EnsurePhotonCallback()
    {
        if (PhotonNetwork.NetworkingClient == null)
        {
            _photonCallbackRegistered = false;
            return;
        }
        if (_photonCallbackRegistered) return;
        try
        {
            PhotonNetwork.AddCallbackTarget(EventCallback);
            MergeRoomHistory();
            _photonCallbackRegistered = true;
            Log.Debug("Photon callback registered and room history merged.");
        }
        catch (Exception ex)
        {
            Log.Error("EnsurePhotonCallback failed", ex);
        }
    }

    // --- Inline ShopPurchaseHistory helpers ---

    private static string NormalizeItemName(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName)) return "unknown";
        var name = itemName.Trim();
        if (name.StartsWith("Item Upgrade Player ", StringComparison.OrdinalIgnoreCase))
            name = name.Substring("Item Upgrade Player ".Length);
        else if (name.StartsWith("Item Upgrade ", StringComparison.OrdinalIgnoreCase))
            name = name.Substring("Item Upgrade ".Length);
        else if (name.StartsWith("Item ", StringComparison.OrdinalIgnoreCase))
            name = name.Substring("Item ".Length);
        return name;
    }

    private static int GetPurchaseCount(string itemName)
    {
        return PurchaseCounts.TryGetValue(NormalizeItemName(itemName), out var count) ? count : 0;
    }

    private static void PurchaseRecordAdded(string itemName)
    {
        var key = NormalizeItemName(itemName);
        PurchaseCounts[key] = GetPurchaseCount(key) + 1;
    }

    private static void PurchaseRecordRemoved(string itemName)
    {
        var key = NormalizeItemName(itemName);
        PurchaseCounts[key] = Math.Max(0, GetPurchaseCount(key) - 1);
    }

    private static string CreatePurchaseSummary()
    {
        if (PurchaseCounts.Count == 0) return "none";
        return string.Join(", ", PurchaseCounts
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => $"{p.Key}:{p.Value}"));
    }

    private static string SerializePurchaseSnapshot()
    {
        return string.Join("|", PurchaseCounts
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}:{p.Value}"));
    }

    private static void MergePurchaseSnapshot(string snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot)) return;
        foreach (var token in snapshot.Split('|'))
        {
            var sep = token.LastIndexOf(':');
            if (sep <= 0 || sep >= token.Length - 1) continue;
            if (!int.TryParse(token.Substring(sep + 1), out var count)) continue;
            var key = NormalizeItemName(Uri.UnescapeDataString(token.Substring(0, sep)));
            PurchaseCounts[key] = Math.Max(GetPurchaseCount(key), Math.Max(0, count));
        }
    }

    private static (int total, IReadOnlyList<(string name, int count)> top) GetPurchaseSummaryData(int maxItems)
    {
        var snapshot = PurchaseCounts
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .ToArray();
        var total = snapshot.Sum(p => p.Value);
        var top = snapshot
            .Where(p => p.Value > 0)
            .OrderByDescending(p => p.Value)
            .ThenBy(p => p.Key, StringComparer.Ordinal)
            .Take(Math.Max(1, maxItems))
            .Select(p => (p.Key, p.Value))
            .ToArray();
        return (total, top);
    }

    // --- Authority helpers ---

    private static bool IsHostOrSingleplayer()
    {
        return !GameManager.Multiplayer() || PhotonNetwork.IsMasterClient;
    }

    // --- Photon event handler ---

    private static void HandleShopHistoryEvent(EventData photonEvent)
    {
        if (photonEvent.Code != ShopHistoryEventCode || photonEvent.CustomData is not string snapshot) return;

        MergePurchaseSnapshot(snapshot);
        Log.Info($"Synced shop purchase history: {CreatePurchaseSummary()}");
    }

    // --- GUI ---

    private static void UpdateSummaryPanel()
    {
        if (_enabled?.Value != true || _showShopSummary?.Value != true) return;

        bool shouldShow;
        try { shouldShow = IsShopLevel(); }
        catch { shouldShow = false; }

        if (!shouldShow)
        {
            if (_summaryPanel != null && _summaryPanel.IsVisible)
                _summaryPanel.SetVisible(false);
            return;
        }

        var (total, top) = GetPurchaseSummaryData(maxItems: 10);
        var lineCount = Math.Max(1, top.Count);
        var panelH = 60f + lineCount * 16f;

        RebuildSummaryPanel(panelH);
        if (_summaryPanel == null) return;
        _summaryPanel.SetVisible(true);

        _summaryTotal!.text = total.ToString(CultureInfo.InvariantCulture) + (total == 1 ? " team pick" : " team picks");
        if (top.Count == 0)
        {
            _summaryItems!.text = "No team purchases yet";
        }
        else
        {
            var lines = top.Select(t => $"{t.name} x{t.count.ToString(CultureInfo.InvariantCulture)}");
            _summaryItems!.text = string.Join("\n", lines);
        }
    }

    private static float _lastPanelHeight;

    private static void RebuildSummaryPanel(float panelH)
    {
        if (_summaryPanel != null && _summaryPanel.Root != null && Math.Abs(_lastPanelHeight - panelH) < 1f) return;

        if (_summaryPanel?.Root != null)
            UnityEngine.Object.Destroy(_summaryPanel.Root);
        _summaryPanel = null;
        _summaryTitle = null;
        _summaryTotal = null;
        _summaryItems = null;

        const float panelW = 280f;
        _lastPanelHeight = panelH;

        _summaryPanel = InfiniHud.CreatePanel("ShopSummary", HudAnchor.TopRight, new Vector2(panelW, panelH), new Vector2(-18f, -18f));
        if (_summaryPanel == null) return;

        InfiniHud.CreateImage(_summaryPanel, "BG", new Color(0.035f, 0.043f, 0.048f, 0.86f),
            size: new Vector2(panelW, panelH));
        InfiniHud.CreateImage(_summaryPanel, "Accent", new Color(1f, 0.76f, 0.30f, 0.95f),
            size: new Vector2(3f, panelH), localPosition: new Vector2(-panelW / 2f + 1.5f, 0f));

        _summaryTitle = InfiniHud.CreateText(_summaryPanel, "Title", "Team Shopping", 14, Color.white,
            TextAlignmentOptions.TopLeft, new Vector2(panelW - 24f, 20f), new Vector2(10f, panelH / 2f - 12f));
        _summaryTotal = InfiniHud.CreateText(_summaryPanel, "Total", "", 11, new Color(0.86f, 0.9f, 0.86f, 0.95f),
            TextAlignmentOptions.TopLeft, new Vector2(panelW - 24f, 16f), new Vector2(10f, panelH / 2f - 30f));
        _summaryItems = InfiniHud.CreateText(_summaryPanel, "Items", "", 11, new Color(0.86f, 0.9f, 0.86f, 0.95f),
            TextAlignmentOptions.TopLeft, new Vector2(panelW - 24f, panelH - 50f), new Vector2(10f, -4f));

        Log.Debug($"Shop summary panel created (h={panelH})");
    }

    // --- Public API called by patches ---

    internal static void ResetRunState()
    {
        PurchaseCounts.Clear();
        _loggedStockApplied = false;
        Log.Debug("Run state cleared (PurchaseCounts, _loggedStockApplied).");
    }

    internal static void ApplyStockOverrides(ShopManager shopManager)
    {
        if (_enabled?.Value != true || shopManager is null || _itemStockOverride is null || _upgradeStockOverride is null || _healthPackStockOverride is null)
        {
            Log.DebugOnce("ApplyStockOverrides.guard", "ApplyStockOverrides skipped: disabled or null guard");
            return;
        }

        if (!IsHostOrSingleplayer()) return;

        EnsurePhotonCallback();

        var prevItems = shopManager.itemSpawnTargetAmount;
        var prevUpgrades = shopManager.itemUpgradesAmount;
        var prevHealthPacks = shopManager.itemHealthPacksAmount;

        shopManager.itemSpawnTargetAmount = ApplyStockOverride(shopManager.itemSpawnTargetAmount, _itemStockOverride.Value);
        shopManager.itemUpgradesAmount = ApplyStockOverride(shopManager.itemUpgradesAmount, _upgradeStockOverride.Value);
        shopManager.itemHealthPacksAmount = ApplyStockOverride(shopManager.itemHealthPacksAmount, _healthPackStockOverride.Value);

        if (!_loggedStockApplied)
        {
            Log.Info($"Applied shop stock: items {prevItems}->{shopManager.itemSpawnTargetAmount}, upgrades {prevUpgrades}->{shopManager.itemUpgradesAmount}, healthPacks {prevHealthPacks}->{shopManager.itemHealthPacksAmount}.");
            _loggedStockApplied = true;
        }
    }

    internal static int ApplyUpgradePrice(float price)
    {
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("ApplyUpgradePrice.guard", "ApplyUpgradePrice skipped: disabled");
            return (int)Math.Max(0, price);
        }

        var multiplier = _upgradePriceMultiplier?.Value ?? 1f;
        var result = (int)Math.Ceiling(Math.Max(0, price) * Math.Max(0, multiplier));
        Log.Debug($"UpgradePrice: {price} * {multiplier} = {result}");
        return result;
    }

    internal static void RecordAdded(ItemAttributes itemAttributes)
    {
        if (_enabled?.Value != true || itemAttributes is null || !IsHostOrSingleplayer())
        {
            Log.DebugOnce("RecordAdded.guard", "RecordAdded skipped: disabled, null, or not host");
            return;
        }

        var name = GetItemName(itemAttributes);
        PurchaseRecordAdded(name);
        PublishHistory();
        Log.Info($"Purchase added: {name}. Summary: {CreatePurchaseSummary()}");
    }

    internal static void RecordRemoved(ItemAttributes itemAttributes)
    {
        if (_enabled?.Value != true || itemAttributes is null || !IsHostOrSingleplayer())
        {
            Log.DebugOnce("RecordRemoved.guard", "RecordRemoved skipped: disabled, null, or not host");
            return;
        }

        var name = GetItemName(itemAttributes);
        PurchaseRecordRemoved(name);
        PublishHistory();
        Log.Info($"Purchase removed: {name}. Summary: {CreatePurchaseSummary()}");
    }

    // --- Private helpers ---

    private static int ApplyStockOverride(int originalStock, int stockOverride)
    {
        if (stockOverride <= 0) return Math.Max(0, originalStock);
        return stockOverride;
    }

    private static string GetItemName(ItemAttributes itemAttributes)
    {
        if (ItemRef is null) return "unknown";
        var item = ItemRef(itemAttributes);
        return item is null ? "unknown" : item.name;
    }

    private static void PublishHistory()
    {
        if (_syncPurchaseHistory?.Value != true) return;

        var snapshot = SerializePurchaseSnapshot();
        if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom is not null)
        {
            PhotonNetwork.CurrentRoom.SetCustomProperties(
                new Hashtable { { ShopHistoryProperty, snapshot } }, null, null);
        }

        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.RaiseEvent(
                ShopHistoryEventCode,
                snapshot,
                new RaiseEventOptions { Receivers = ReceiverGroup.Others },
                SendOptions.SendReliable);
        }
    }

    private static void MergeRoomHistory()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null) return;
        if (!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(ShopHistoryProperty, out var payload) || payload is not string snapshot) return;

        MergePurchaseSnapshot(snapshot);
        Log.Info($"Merged room shop history: {CreatePurchaseSummary()}");
    }

    private static bool IsShopLevel()
    {
        return GameState.IsInShop();
    }

    private sealed class ShopHistoryEventCallback : IOnEventCallback
    {
        public void OnEvent(EventData photonEvent)
        {
            try
            {
                HandleShopHistoryEvent(photonEvent);
            }
            catch (Exception ex)
            {
                Log.Error($"OnEvent callback failed for code={photonEvent.Code}", ex);
            }
        }
    }
}
