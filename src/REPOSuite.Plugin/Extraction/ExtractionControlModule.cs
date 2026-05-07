using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using REPOSuite.Core.Extraction;
using REPOSuite.Core.Logging;
using UnityEngine;

namespace REPOSuite.Plugin.Extraction;

internal sealed class ExtractionControlModule
{
    private const string ModuleName = "ExtractionControl";

    private readonly ConditionalWeakTable<ExtractionPoint, ExtractionPointState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<bool> _requireSecondPress;
    private readonly ConfigEntry<float> _confirmationWindowSeconds;

    public ExtractionControlModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Extraction Control", "Enabled", true, "Enable extraction activation safeguards.");
        _requireSecondPress = config.Bind("Extraction Control", "RequireSecondPress", true, "Require a second extraction button press before activation.");
        _confirmationWindowSeconds = config.Bind("Extraction Control", "ConfirmationWindowSeconds", 5f, "Seconds allowed between extraction confirmation presses.");
    }

    public static ExtractionControlModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new ExtractionControlModule(config, logger);
        logger.Info(ModuleName, "Extraction Control module initialized.");
    }

    public bool ShouldAllowClick(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null)
        {
            return true;
        }

        var state = _states.GetOrCreateValue(extractionPoint);
        var policy = new ExtractionControlPolicy(
            _enabled.Value,
            _requireSecondPress.Value,
            _confirmationWindowSeconds.Value);

        var result = policy.Evaluate(Time.time, state.LastBlockedPressAtSeconds);
        state.LastBlockedPressAtSeconds = result.BlockedPressAtSeconds;

        if (!result.AllowActivation)
        {
            _logger.Info(ModuleName, "Extraction activation blocked pending confirmation press.");
        }

        return result.AllowActivation;
    }

    private sealed class ExtractionPointState
    {
        public float? LastBlockedPressAtSeconds { get; set; }
    }
}
