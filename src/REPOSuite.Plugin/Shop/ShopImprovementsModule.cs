using BepInEx.Configuration;
using HarmonyLib;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Shop;

namespace REPOSuite.Plugin.Shop;

internal sealed class ShopImprovementsModule
{
    private const string ModuleName = "ShopImprovements";

    private static readonly AccessTools.FieldRef<ItemAttributes, Item> ItemRef =
        AccessTools.FieldRefAccess<ItemAttributes, Item>("item");

    private readonly ShopPurchaseHistory _purchaseHistory = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<int> _itemStockOverride;
    private readonly ConfigEntry<int> _upgradeStockOverride;
    private readonly ConfigEntry<int> _healthPackStockOverride;
    private readonly ConfigEntry<float> _upgradePriceMultiplier;
    private bool _loggedStockApplied;

    public ShopImprovementsModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Shop Improvements", "Enabled", true, "Enable configurable shop stock and purchase tracking.");
        _itemStockOverride = config.Bind("Shop Improvements", "ItemStockOverride", 0, "Override general shop item stock when greater than zero.");
        _upgradeStockOverride = config.Bind("Shop Improvements", "UpgradeStockOverride", 0, "Override shop upgrade stock when greater than zero.");
        _healthPackStockOverride = config.Bind("Shop Improvements", "HealthPackStockOverride", 0, "Override shop health pack stock when greater than zero.");
        _upgradePriceMultiplier = config.Bind("Shop Improvements", "UpgradePriceMultiplier", 1f, "Multiplier applied to upgrade shop prices.");
    }

    public static ShopImprovementsModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new ShopImprovementsModule(config, logger);
        logger.Info(ModuleName, "Shop Improvements module initialized.");
    }

    public void ApplyStockOverrides(ShopManager shopManager)
    {
        if (!_enabled.Value || shopManager is null)
        {
            return;
        }

        shopManager.itemSpawnTargetAmount = CreatePolicy(_itemStockOverride.Value).ApplyStockOverride(shopManager.itemSpawnTargetAmount);
        shopManager.itemUpgradesAmount = CreatePolicy(_upgradeStockOverride.Value).ApplyStockOverride(shopManager.itemUpgradesAmount);
        shopManager.itemHealthPacksAmount = CreatePolicy(_healthPackStockOverride.Value).ApplyStockOverride(shopManager.itemHealthPacksAmount);

        if (!_loggedStockApplied)
        {
            _logger.Info(ModuleName, "Applied shop stock configuration.");
            _loggedStockApplied = true;
        }
    }

    public int ApplyUpgradePrice(float price)
    {
        return CreatePolicy(stockOverride: 0).ApplyPriceMultiplier((int)price);
    }

    public void RecordAdded(ItemAttributes itemAttributes)
    {
        if (!_enabled.Value || itemAttributes is null)
        {
            return;
        }

        _purchaseHistory.RecordAdded(GetItemName(itemAttributes));
    }

    public void RecordRemoved(ItemAttributes itemAttributes)
    {
        if (!_enabled.Value || itemAttributes is null)
        {
            return;
        }

        _purchaseHistory.RecordRemoved(GetItemName(itemAttributes));
    }

    private ShopImprovementPolicy CreatePolicy(int stockOverride)
    {
        return new ShopImprovementPolicy(_enabled.Value, stockOverride, _upgradePriceMultiplier.Value);
    }

    private static string GetItemName(ItemAttributes itemAttributes)
    {
        var item = ItemRef(itemAttributes);
        return item is null ? "unknown" : item.name;
    }
}
