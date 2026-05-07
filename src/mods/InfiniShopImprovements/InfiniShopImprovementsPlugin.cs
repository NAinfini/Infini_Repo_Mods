using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Shop;

namespace InfiniShopImprovements;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniShopImprovementsPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.shopimprovements";
    public const string PluginName = "InfiniShopImprovements";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<ItemAttributes, Item> ItemRef =
        AccessTools.FieldRefAccess<ItemAttributes, Item>("item");

    private static readonly ShopPurchaseHistory PurchaseHistory = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _itemStockOverride;
    private static ConfigEntry<int>? _upgradeStockOverride;
    private static ConfigEntry<int>? _healthPackStockOverride;
    private static ConfigEntry<float>? _upgradePriceMultiplier;
    private static bool _loggedStockApplied;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniShopImprovements", "Enabled", true, "Enable configurable shop stock and purchase tracking.");
        _itemStockOverride = Config.Bind("InfiniShopImprovements", "ItemStockOverride", 0, "Override general shop item stock when greater than zero.");
        _upgradeStockOverride = Config.Bind("InfiniShopImprovements", "UpgradeStockOverride", 0, "Override shop upgrade stock when greater than zero.");
        _healthPackStockOverride = Config.Bind("InfiniShopImprovements", "HealthPackStockOverride", 0, "Override shop health pack stock when greater than zero.");
        _upgradePriceMultiplier = Config.Bind("InfiniShopImprovements", "UpgradePriceMultiplier", 1f, "Multiplier applied to upgrade shop prices.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniShopImprovementsPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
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
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Shop list updated: {PurchaseHistory.CreateSummary()}.");
    }

    internal static void RecordRemoved(ItemAttributes itemAttributes)
    {
        if (!IsConfiguredAndEnabled() || itemAttributes is null)
        {
            return;
        }

        PurchaseHistory.RecordRemoved(GetItemName(itemAttributes));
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
}
