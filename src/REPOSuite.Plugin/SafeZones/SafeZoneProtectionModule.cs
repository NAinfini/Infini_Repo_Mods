using BepInEx.Configuration;
using HarmonyLib;
using REPOSuite.Core.Logging;
using REPOSuite.Core.SafeZones;

namespace REPOSuite.Plugin.SafeZones;

internal sealed class SafeZoneProtectionModule
{
    private const string ModuleName = "SafeZoneProtection";

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar> PlayerAvatarRef =
        AccessTools.FieldRefAccess<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool> InTruckRef =
        AccessTools.FieldRefAccess<RoomVolumeCheck, bool>("inTruck");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool> InExtractionPointRef =
        AccessTools.FieldRefAccess<RoomVolumeCheck, bool>("inExtractionPoint");

    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<bool> _protectTruck;
    private readonly ConfigEntry<bool> _protectExtraction;
    private bool _loggedProtectedDamage;

    public SafeZoneProtectionModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Safe Zone Protection", "Enabled", true, "Prevent configured player damage while inside safe zones.");
        _protectTruck = config.Bind("Safe Zone Protection", "ProtectTruck", true, "Prevent player damage while inside the truck.");
        _protectExtraction = config.Bind("Safe Zone Protection", "ProtectExtraction", true, "Prevent player damage while inside the extraction zone.");
    }

    public static SafeZoneProtectionModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new SafeZoneProtectionModule(config, logger);
        logger.Info(ModuleName, "Safe Zone Protection module initialized.");
    }

    public bool ShouldAllowPlayerDamage(PlayerHealth playerHealth)
    {
        if (playerHealth is null)
        {
            return true;
        }

        var playerAvatar = PlayerAvatarRef(playerHealth);
        var roomVolumeCheck = playerAvatar?.RoomVolumeCheck;
        if (roomVolumeCheck is null)
        {
            return true;
        }

        var policy = new SafeZoneProtectionPolicy(_enabled.Value, _protectTruck.Value, _protectExtraction.Value);
        var shouldBlock = policy.ShouldBlockPlayerDamage(
            InTruckRef(roomVolumeCheck),
            InExtractionPointRef(roomVolumeCheck));

        if (shouldBlock && !_loggedProtectedDamage)
        {
            _logger.Debug(ModuleName, "Blocked player damage inside a configured safe zone.");
            _loggedProtectedDamage = true;
        }

        return !shouldBlock;
    }
}
