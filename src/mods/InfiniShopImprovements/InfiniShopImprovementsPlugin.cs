using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;
using REPOSuite.Core.Shop;

namespace InfiniShopImprovements;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniShopImprovementsPlugin : BaseUnityPlugin, IOnEventCallback
{
    public const string PluginGuid = "nainf.infini.shopimprovements";
    public const string PluginName = "InfiniShopImprovements";
    public const string PluginVersion = "0.1.0";
    private const byte ShopHistoryEventCode = 73;
    private const string ShopHistoryProperty = "InfiniShopHistory";

    private static readonly AccessTools.FieldRef<ItemAttributes, Item> ItemRef =
        AccessTools.FieldRefAccess<ItemAttributes, Item>("item");

    private static readonly ShopPurchaseHistory PurchaseHistory = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _itemStockOverride;
    private static ConfigEntry<int>? _upgradeStockOverride;
    private static ConfigEntry<int>? _healthPackStockOverride;
    private static ConfigEntry<float>? _upgradePriceMultiplier;
    private static ConfigEntry<bool>? _syncPurchaseHistory;
    private static bool _loggedStockApplied;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniShopImprovements", "Enabled", true, "Enable configurable shop stock and purchase tracking.");
        _itemStockOverride = Config.Bind("InfiniShopImprovements", "ItemStockOverride", 0, new ConfigDescription("Override general shop item stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _upgradeStockOverride = Config.Bind("InfiniShopImprovements", "UpgradeStockOverride", 0, new ConfigDescription("Override shop upgrade stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _healthPackStockOverride = Config.Bind("InfiniShopImprovements", "HealthPackStockOverride", 0, new ConfigDescription("Override shop health pack stock when greater than zero.", new AcceptableValueRange<int>(0, 99)));
        _upgradePriceMultiplier = Config.Bind("InfiniShopImprovements", "UpgradePriceMultiplier", 1f, new ConfigDescription("Multiplier applied to upgrade shop prices.", new AcceptableValueRange<float>(0f, 10f)));
        _syncPurchaseHistory = Config.Bind("InfiniShopImprovements", "SyncPurchaseHistory", true, "Sync compact purchase-history diagnostics through Photon events and room properties.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniShopImprovementsPlugin).Assembly);
        PhotonNetwork.AddCallbackTarget(this);
        MergeRoomHistory();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
        _harmony?.UnpatchSelf();
    }

    public void OnEvent(EventData photonEvent)
    {
        if (photonEvent.Code != ShopHistoryEventCode || photonEvent.CustomData is not string snapshot)
        {
            return;
        }

        PurchaseHistory.MergeSerializedSnapshot(snapshot);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Synced shop purchase history: {PurchaseHistory.CreateSummary()}.");
    }

    internal static void ApplyStockOverrides(ShopManager shopManager)
    {
        if (!IsConfiguredAndEnabled() || shopManager is null || _itemStockOverride is null || _upgradeStockOverride is null || _healthPackStockOverride is null)
        {
            return;
        }

        shopManager.itemSpawnTargetAmount = CreatePolicy(_itemStockOverride.Value).ApplyStockOverride(shopManager.itemSpawnTargetAmount);
        shopManager.itemUpgradesAmount = CreatePolicy(_upgradeStockOverride.Value).ApplyStockOverride(shopManager.itemUpgradesAmount);
        shopManager.itemHealthPacksAmount = CreatePolicy(_healthPackStockOverride.Value).ApplyStockOverride(shopManager.itemHealthPacksAmount);

        if (!_loggedStockApplied)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied shop stock configuration.");
            _loggedStockApplied = true;
        }
    }

    internal static int ApplyUpgradePrice(float price)
    {
        return CreatePolicy(stockOverride: 0).ApplyPriceMultiplier((int)price);
    }

    internal static void RecordAdded(ItemAttributes itemAttributes)
    {
        if (!IsConfiguredAndEnabled() || itemAttributes is null)
        {
            return;
        }

        PurchaseHistory.RecordAdded(GetItemName(itemAttributes));
        PublishHistory();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Shop list updated: {PurchaseHistory.CreateSummary()}.");
    }

    internal static void RecordRemoved(ItemAttributes itemAttributes)
    {
        if (!IsConfiguredAndEnabled() || itemAttributes is null)
        {
            return;
        }

        PurchaseHistory.RecordRemoved(GetItemName(itemAttributes));
        PublishHistory();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Shop list updated: {PurchaseHistory.CreateSummary()}.");
    }

    private static ShopImprovementPolicy CreatePolicy(int stockOverride)
    {
        return new ShopImprovementPolicy(
            _enabled?.Value == true,
            stockOverride,
            _upgradePriceMultiplier?.Value ?? 1f);
    }

    private static bool IsConfiguredAndEnabled()
    {
        return _enabled?.Value == true;
    }

    private static string GetItemName(ItemAttributes itemAttributes)
    {
        var item = ItemRef(itemAttributes);
        return item is null ? "unknown" : item.name;
    }

    private static void PublishHistory()
    {
        if (_syncPurchaseHistory?.Value != true)
        {
            return;
        }

        var snapshot = PurchaseHistory.SerializeSnapshot();
        if (PhotonNetwork.CurrentRoom is not null)
        {
            PhotonNetwork.CurrentRoom.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { ShopHistoryProperty, snapshot } }, null, null);
        }

        if (!PhotonNetwork.InRoom)
        {
            return;
        }

        PhotonNetwork.RaiseEvent(
            ShopHistoryEventCode,
            snapshot,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable);
    }

    private static void MergeRoomHistory()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null ||
            !PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(ShopHistoryProperty, out var payload) ||
            payload is not string snapshot)
        {
            return;
        }

        PurchaseHistory.MergeSerializedSnapshot(snapshot);
    }
}
