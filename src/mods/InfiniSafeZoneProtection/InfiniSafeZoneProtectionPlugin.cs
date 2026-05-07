using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.SafeZones;

namespace InfiniSafeZoneProtection;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSafeZoneProtectionPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.safezoneprotection";
    public const string PluginName = "InfiniSafeZoneProtection";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar> PlayerAvatarRef =
        AccessTools.FieldRefAccess<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool> InTruckRef =
        AccessTools.FieldRefAccess<RoomVolumeCheck, bool>("inTruck");

    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool> InExtractionPointRef =
        AccessTools.FieldRefAccess<RoomVolumeCheck, bool>("inExtractionPoint");

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _protectTruck;
    private static ConfigEntry<bool>? _protectExtraction;
    private static bool _loggedProtectedDamage;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSafeZoneProtection", "Enabled", true, "Prevent configured player damage while inside safe zones.");
        _protectTruck = Config.Bind("InfiniSafeZoneProtection", "ProtectTruck", true, "Prevent player damage while inside the truck.");
        _protectExtraction = Config.Bind("InfiniSafeZoneProtection", "ProtectExtraction", true, "Prevent player damage while inside the extraction zone.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSafeZoneProtectionPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static bool ShouldAllowPlayerDamage(PlayerHealth playerHealth)
    {
        if (playerHealth is null || _enabled is null || _protectTruck is null || _protectExtraction is null)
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
            InfiniCorePlugin.SharedLogger.Debug(PluginName, "Blocked player damage inside a configured safe zone.");
            _loggedProtectedDamage = true;
        }

        return !shouldBlock;
    }
}
