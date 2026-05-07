using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using HarmonyLib;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Revive;

namespace REPOSuite.Plugin.Revive;

internal sealed class ReviveHeadModule
{
    private const string ModuleName = "ReviveHead";

    private static readonly AccessTools.FieldRef<PlayerDeathHead, bool> InTruckRef =
        AccessTools.FieldRefAccess<PlayerDeathHead, bool>("inTruck");

    private static readonly AccessTools.FieldRef<PlayerDeathHead, bool> InExtractionPointRef =
        AccessTools.FieldRefAccess<PlayerDeathHead, bool>("inExtractionPoint");

    private readonly ConditionalWeakTable<PlayerDeathHead, ReviveHeadState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<bool> _reviveInTruck;
    private readonly ConfigEntry<bool> _reviveInExtraction;

    public ReviveHeadModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Revive Head", "Enabled", true, "Enable reviving dead players when their head reaches a configured zone.");
        _reviveInTruck = config.Bind("Revive Head", "ReviveInTruck", true, "Revive when the head reaches the truck.");
        _reviveInExtraction = config.Bind("Revive Head", "ReviveInExtraction", true, "Revive when the head reaches the extraction zone.");
    }

    public static ReviveHeadModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new ReviveHeadModule(config, logger);
        logger.Info(ModuleName, "Revive Head module initialized.");
    }

    public void Tick(PlayerDeathHead deathHead)
    {
        if (deathHead is null)
        {
            return;
        }

        var state = _states.GetOrCreateValue(deathHead);
        var policy = new ReviveHeadPolicy(_enabled.Value, _reviveInTruck.Value, _reviveInExtraction.Value);
        if (!policy.ShouldRevive(InTruckRef(deathHead), InExtractionPointRef(deathHead), state.HasRevived))
        {
            return;
        }

        deathHead.Revive();
        state.HasRevived = true;
        _logger.Info(ModuleName, "Revived player from death head zone trigger.");
    }

    private sealed class ReviveHeadState
    {
        public bool HasRevived { get; set; }
    }
}
