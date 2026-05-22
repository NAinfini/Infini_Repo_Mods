using System;
using System.Globalization;

namespace REPOSuite.Core.TeamStatusHud;

public sealed class TeamStatusHudModel
{
    private TeamStatusHudModel(
        int alivePlayers,
        int totalPlayers,
        int mapValue,
        int cartValue,
        int extractionValue,
        int extractionGoal)
    {
        AlivePlayers = Math.Max(0, alivePlayers);
        TotalPlayers = Math.Max(AlivePlayers, totalPlayers);
        MapValue = Math.Max(0, mapValue);
        CartValue = Math.Max(0, cartValue);
        ExtractionValue = Math.Max(0, extractionValue);
        ExtractionGoal = Math.Max(0, extractionGoal);
        RemainingMapValue = Math.Max(0, MapValue - CartValue - ExtractionValue);
        ExtractionProgress = ExtractionGoal <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)ExtractionValue / ExtractionGoal));
        LootPipelineProgress = ExtractionGoal <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)(ExtractionValue + CartValue) / ExtractionGoal));
    }

    public int AlivePlayers { get; }

    public int TotalPlayers { get; }

    public int MapValue { get; }

    public int CartValue { get; }

    public int ExtractionValue { get; }

    public int ExtractionGoal { get; }

    public int RemainingMapValue { get; }

    public float ExtractionProgress { get; }

    public float LootPipelineProgress { get; }

    public string LootPipelineProgressText => FormatPercent(LootPipelineProgress);

    public string AliveText => $"{AlivePlayers.ToString(CultureInfo.InvariantCulture)} / {TotalPlayers.ToString(CultureInfo.InvariantCulture)} alive";

    public string CartText => FormatCurrency(CartValue);

    public string ExtractionText => $"{FormatCurrency(ExtractionValue)} / {FormatCurrency(ExtractionGoal)}";

    public string RemainingMapText => FormatCurrency(RemainingMapValue);

    public static TeamStatusHudModel Build(
        int alivePlayers,
        int totalPlayers,
        int mapValue,
        int cartValue,
        int extractionValue,
        int extractionGoal)
    {
        return new TeamStatusHudModel(alivePlayers, totalPlayers, mapValue, cartValue, extractionValue, extractionGoal);
    }

    private static string FormatCurrency(int value)
    {
        return string.Concat("$", Math.Max(0, value).ToString("N0", CultureInfo.InvariantCulture));
    }

    private static string FormatPercent(float value)
    {
        return string.Concat(Math.Round(Math.Max(0f, Math.Min(1f, value)) * 100f).ToString(CultureInfo.InvariantCulture), "%");
    }
}
