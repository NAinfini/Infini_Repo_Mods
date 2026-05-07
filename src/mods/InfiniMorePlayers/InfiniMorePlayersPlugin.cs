using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.MorePlayers;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace InfiniMorePlayers;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniMorePlayersPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.moreplayers";
    public const string PluginName = "InfiniMorePlayers";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _maxPlayers;
    private static ConfigEntry<int>? _hardLimit;
    private static ConfigEntry<bool>? _skipLobbyConfirmations;
    private static bool _loggedCompatibility;
    private static string? _lastLoggedLobbyCount;
    private static bool _loggedConfirmationSkip;
    private static readonly AccessTools.FieldRef<MenuPageLobby, IList> LobbyPlayersRef =
        AccessTools.FieldRefAccess<MenuPageLobby, IList>("lobbyPlayers");

    private static readonly AccessTools.FieldRef<MenuPageLobby, object> RoomNameTextRef =
        AccessTools.FieldRefAccess<MenuPageLobby, object>("roomNameText");

    private static readonly AccessTools.FieldRef<MenuButton, MenuPage> ButtonParentPageRef =
        AccessTools.FieldRefAccess<MenuButton, MenuPage>("parentPage");

    private static readonly AccessTools.FieldRef<MenuButton, MenuButtonPopUp> ButtonPopUpRef =
        AccessTools.FieldRefAccess<MenuButton, MenuButtonPopUp>("menuButtonPopUp");

    private static readonly AccessTools.FieldRef<MenuButtonPopUp, bool> PopUpDisabledRef =
        AccessTools.FieldRefAccess<MenuButtonPopUp, bool>("disabled");

    private static readonly AccessTools.FieldRef<MenuElementServer, MenuElementHover> ServerHoverRef =
        AccessTools.FieldRefAccess<MenuElementServer, MenuElementHover>("menuElementHover");

    private static readonly AccessTools.FieldRef<MenuElementHover, bool> ServerIsHoveringRef =
        AccessTools.FieldRefAccess<MenuElementHover, bool>("isHovering");

    private static readonly MethodInfo ServerOnButtonMethod =
        AccessTools.Method(typeof(MenuElementServer), "OnButton");

    private static readonly MethodInfo ServerUpdateIntroMethod =
        AccessTools.Method(typeof(MenuElementServer), "UpdateIntro");

    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniMorePlayers", "Enabled", true, "Enable larger lobby player caps.");
        _maxPlayers = Config.Bind("InfiniMorePlayers", "MaxPlayers", 12, new ConfigDescription("Configured lobby player cap.", new AcceptableValueRange<int>(1, 32)));
        _hardLimit = Config.Bind("InfiniMorePlayers", "HardLimit", 16, new ConfigDescription("Safety cap for configured max players.", new AcceptableValueRange<int>(1, 32)));
        _skipLobbyConfirmations = Config.Bind("InfiniMorePlayers", "SkipLobbyConfirmations", true, "Skip public/private/join lobby confirmation popups.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniMorePlayersPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Apply(GameManager gameManager)
    {
        if (gameManager is null || _enabled is null || _maxPlayers is null || _hardLimit is null)
        {
            return;
        }

        var policy = new MorePlayersPolicy(_enabled.Value, _maxPlayers.Value, _hardLimit.Value);
        var resolvedMaxPlayers = policy.ResolveMaxPlayers(GameManager.maxPlayersDefault);

        gameManager.maxPlayers = resolvedMaxPlayers;
        gameManager.maxPlayersPhoton = resolvedMaxPlayers;
        gameManager.matchmakingMaxPlayers = true;

        if (!_loggedCompatibility)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, policy.BuildCompatibilityMessage());
            _loggedCompatibility = true;
        }
    }

    internal static void ApplyLobbyUi(MenuPageLobby lobby)
    {
        if (lobby is null || _enabled is null || _maxPlayers is null || _hardLimit is null)
        {
            return;
        }

        var policy = new MorePlayersPolicy(_enabled.Value, _maxPlayers.Value, _hardLimit.Value);
        var countText = policy.BuildLobbyCountText(LobbyPlayersRef(lobby)?.Count ?? 0, GameManager.maxPlayersDefault);
        var roomNameText = RoomNameTextRef(lobby);
        if (roomNameText is not null)
        {
            ApplyCountText(roomNameText, policy, countText);
        }

        if (!string.Equals(_lastLoggedLobbyCount, countText, System.StringComparison.Ordinal))
        {
            _lastLoggedLobbyCount = countText;
            InfiniCorePlugin.SharedLogger.Info(PluginName, $"Lobby count {countText}.");
        }
    }

    private static void ApplyCountText(object textObject, MorePlayersPolicy policy, string countText)
    {
        var textProperty = textObject.GetType().GetProperty("text", BindingFlags.Public | BindingFlags.Instance);
        if (textProperty is null || textProperty.PropertyType != typeof(string))
        {
            InfiniCorePlugin.SharedLogger.Warning(PluginName, "Could not update lobby count UI; text property was not found.");
            return;
        }

        var currentText = textProperty.GetValue(textObject) as string ?? string.Empty;
        var updatedText = policy.BuildLobbyRoomNameWithCount(currentText, countText);
        if (string.Equals(currentText, updatedText, System.StringComparison.Ordinal))
        {
            return;
        }

        textProperty.SetValue(textObject, updatedText);
    }

    internal static void DisableLobbyConfirmation(MenuButton button)
    {
        if (_enabled?.Value != true || _skipLobbyConfirmations?.Value != true || button is null)
        {
            return;
        }

        var popup = ButtonPopUpRef(button);
        if (popup is null)
        {
            return;
        }

        if (!IsLobbyConfirmationButton(button))
        {
            return;
        }

        PopUpDisabledRef(popup) = true;
        LogConfirmationSkipOnce();
    }

    internal static bool HandleServerElementSelection(MenuElementServer server)
    {
        if (_enabled?.Value != true || _skipLobbyConfirmations?.Value != true || server is null)
        {
            return true;
        }

        ServerUpdateIntroMethod?.Invoke(server, null);
        var hover = ServerHoverRef(server);
        if (hover is null || !ServerIsHoveringRef(hover))
        {
            return true;
        }

        if (!Input.GetMouseButtonDown(0) &&
            (!SemiFunc.InputDown(InputKey.Confirm) || !SemiFunc.NoTextInputsActive()))
        {
            return true;
        }

        ServerOnButtonMethod.Invoke(server, null);
        LogConfirmationSkipOnce();
        return false;
    }

    private static bool IsLobbyConfirmationButton(MenuButton button)
    {
        var parentPage = ButtonParentPageRef(button);
        if (parentPage is not null)
        {
            if (parentPage.GetComponent<MenuPagePublicGameChoice>() is not null ||
                parentPage.GetComponent<MenuPageServerListCreateNew>() is not null)
            {
                return true;
            }

            var pageName = parentPage.name ?? string.Empty;
            if (ContainsLobbyKeyword(pageName))
            {
                return true;
            }
        }

        return ContainsLobbyKeyword(button.buttonTextString) ||
            ContainsLobbyKeyword(button.name) ||
            ContainsLobbyKeyword(button.gameObject?.name);
    }

    private static bool ContainsLobbyKeyword(string? value)
    {
        var text = value ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return text.IndexOf("public", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("private", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("host", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("join", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("server", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("lobby", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("random", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static void LogConfirmationSkipOnce()
    {
        if (_loggedConfirmationSkip)
        {
            return;
        }

        _loggedConfirmationSkip = true;
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Skipping lobby confirmation popups.");
    }
}
