using BepInEx.Configuration;
using HarmonyLib;
using REPOSuite.Core.Health;
using REPOSuite.Core.Logging;
using UnityEngine;

namespace REPOSuite.Plugin.Health;

internal sealed class SharedHealthPacksModule
{
    private const string ModuleName = "SharedHealthPacks";

    private static readonly AccessTools.FieldRef<ItemHealthPack, ItemToggle> ItemToggleRef =
        AccessTools.FieldRefAccess<ItemHealthPack, ItemToggle>("itemToggle");

    private static readonly AccessTools.FieldRef<ItemToggle, int> PlayerTogglePhotonIdRef =
        AccessTools.FieldRefAccess<ItemToggle, int>("playerTogglePhotonID");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> HealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> MaxHealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("maxHealth");

    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private bool _loggedSharedHeal;

    public SharedHealthPacksModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Shared Health Packs", "Enabled", true, "Heal teammates when a health pack is used.");
    }

    public static SharedHealthPacksModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new SharedHealthPacksModule(config, logger);
        logger.Info(ModuleName, "Shared Health Packs module initialized.");
    }

    public void ShareHeal(ItemHealthPack healthPack)
    {
        if (healthPack is null)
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
            _logger.Info(ModuleName, $"Shared health pack healing applied to {healedPlayers} teammate(s).");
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
