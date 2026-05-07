using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Health;
using UnityEngine;

namespace InfiniSharedHealthPacks;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSharedHealthPacksPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.sharedhealthpacks";
    public const string PluginName = "InfiniSharedHealthPacks";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<ItemHealthPack, ItemToggle> ItemToggleRef =
        AccessTools.FieldRefAccess<ItemHealthPack, ItemToggle>("itemToggle");

    private static readonly AccessTools.FieldRef<ItemToggle, int> PlayerTogglePhotonIdRef =
        AccessTools.FieldRefAccess<ItemToggle, int>("playerTogglePhotonID");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> HealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> MaxHealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("maxHealth");

    private static ConfigEntry<bool>? _enabled;
    private static bool _loggedSharedHeal;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSharedHealthPacks", "Enabled", true, "Heal teammates when a health pack is used.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSharedHealthPacksPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void ShareHeal(ItemHealthPack healthPack)
    {
        if (healthPack is null || _enabled is null)
        {
            return;
        }

        var originalUser = GetOriginalUser(healthPack);
        var policy = new SharedHealthPackPolicy(_enabled.Value, healthPack.healAmount);
        var playerHealths = Object.FindObjectsOfType<PlayerHealth>();
        var healedPlayers = 0;

        foreach (var playerHealth in playerHealths)
        {
            if (playerHealth is null || ReferenceEquals(playerHealth, originalUser?.playerHealth))
            {
                continue;
            }

            var healAmount = policy.CalculateHeal(
                HealthRef(playerHealth),
                MaxHealthRef(playerHealth),
                isOriginalUser: false);

            if (healAmount <= 0)
            {
                continue;
            }

            playerHealth.HealOther(healAmount, effect: true);
            healedPlayers++;
        }

        if (healedPlayers > 0 && !_loggedSharedHeal)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Shared health pack healing applied to {healedPlayers} teammate(s).");
            _loggedSharedHeal = true;
        }
    }

    private static PlayerAvatar? GetOriginalUser(ItemHealthPack healthPack)
    {
        var itemToggle = ItemToggleRef(healthPack);
        var photonId = PlayerTogglePhotonIdRef(itemToggle);
        return SemiFunc.PlayerAvatarGetFromPhotonID(photonId);
    }
}
