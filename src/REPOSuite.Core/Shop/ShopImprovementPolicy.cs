using System;

namespace REPOSuite.Core.Shop;

public sealed class ShopImprovementPolicy
{
    public ShopImprovementPolicy(bool isEnabled, int stockOverride, float priceMultiplier)
    {
        IsEnabled = isEnabled;
        StockOverride = Math.Max(0, stockOverride);
        PriceMultiplier = Math.Max(0, priceMultiplier);
    }

    public bool IsEnabled { get; }

    public int StockOverride { get; }

    public float PriceMultiplier { get; }

    public int ApplyStockOverride(int originalStock)
    {
        if (!IsEnabled || StockOverride <= 0)
        {
            return Math.Max(0, originalStock);
        }

        return StockOverride;
    }

    public int ApplyPriceMultiplier(int originalPrice)
    {
        var normalizedPrice = Math.Max(0, originalPrice);
        if (!IsEnabled)
        {
            return normalizedPrice;
        }

        return (int)Math.Ceiling(normalizedPrice * PriceMultiplier);
    }
}
