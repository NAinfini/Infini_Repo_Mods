using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InfiniEndScreenSummary;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniEndScreenSummaryPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.endscreensummary";
    public const string PluginName = "InfiniEndScreenSummary";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static readonly AccessTools.FieldRef<EnemyHealth, PlayerAvatar>? EnemyHurtPlayerRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, PlayerAvatar>("onObjectHurtPlayer");
    private static readonly AccessTools.FieldRef<EnemyHealth, int>? EnemyHealthCurrentRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, int>("healthCurrent");
    private static readonly AccessTools.FieldRef<EnemyHealth, bool>? EnemyDeadRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, bool>("dead");
    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar>? PlayerAvatarRef =
        SafeAccessTools.SafeFieldRef<PlayerHealth, PlayerAvatar>("playerAvatar");
    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>? ImpactPhysGrabRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObjectImpactDetector, PhysGrabObject>("physGrabObject");
    private static readonly AccessTools.FieldRef<PhysGrabObject, PlayerAvatar>? LastPlayerGrabbingRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObject, PlayerAvatar>("lastPlayerGrabbing");
    private static readonly AccessTools.FieldRef<ValuableObject, float>? DollarValueCurrentRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, float>("dollarValueCurrent");
    private static readonly AccessTools.FieldRef<ValuableObject, Dictionary<PhysGrabber, float>>? PlayerGrabbedTimeRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, Dictionary<PhysGrabber, float>>("playerGrabbedTime");
    private static readonly AccessTools.FieldRef<ValuableObject, Dictionary<PhysGrabCart, Dictionary<PhysGrabber, float>>>? CartSnapshotsRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, Dictionary<PhysGrabCart, Dictionary<PhysGrabber, float>>>("cartSnapshots");
    private static readonly AccessTools.FieldRef<ValuableObject, PhysGrabObjectImpactDetector>? ValuableImpactRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, PhysGrabObjectImpactDetector>("impactDetector");
    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabCart>? CurrentCartRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObjectImpactDetector, PhysGrabCart>("currentCart");
    private static readonly AccessTools.FieldRef<PhysGrabber, PlayerAvatar>? GrabberAvatarRef =
        SafeAccessTools.SafeFieldRef<PhysGrabber, PlayerAvatar>("playerAvatar");
    private static readonly AccessTools.FieldRef<PlayerAvatar, string>? PlayerNameRef =
        SafeAccessTools.SafeFieldRef<PlayerAvatar, string>("playerName");
    private static readonly AccessTools.FieldRef<PlayerAvatar, string>? SteamIdRef =
        SafeAccessTools.SafeFieldRef<PlayerAvatar, string>("steamID");
    private static readonly AccessTools.FieldRef<HurtCollider, PlayerAvatar>? HurtColliderPlayerRef =
        SafeAccessTools.SafeFieldRef<HurtCollider, PlayerAvatar>("playerCausingHurt");

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _showModal;
    private static ConfigEntry<float>? _modalAutoHide;
    private static ConfigEntry<KeyboardShortcut>? _reopenKey;
    private static readonly Tracker Stats = new();
    private static float _levelStartTime;
    private static string? _lastDamagePlayer;
    private static readonly HashSet<int> RecordedValuables = new();
    private static readonly HashSet<int> DestroyedValuables = new();
    private static readonly Dictionary<int, int> ValuableValues = new();
    private static readonly Dictionary<int, int> ValuableOriginalValues = new();
    private static readonly Dictionary<int, string> GrabberNameCache = new();
    private static readonly Dictionary<int, Dictionary<string, float>> ValuableGrabWeightCache = new();
    private static bool _wasInLevel;

    // Tracks the player who is currently dealing enemy damage via HurtCollider.
    // Set by HurtColliderEnemyHurtPatch prefix, consumed by EnemyHealth.Hurt/Death prefixes.
    internal static string? PendingHurtColliderPlayer;

    private static Summary? _lastSummary;
    private static Summary? _pendingSummary;
    private static bool _modalVisible;
    private static float _modalHideAt;
    private static bool _waitingForShop;
    private static float _showInShopAt;

    private static InfiniHud.HudPanel? _panel;
    private static InfiniHud.HudTile? _tileTime;
    private static InfiniHud.HudTile? _tileExtracted;
    private static InfiniHud.HudTile? _tileLost;
    private static InfiniHud.HudTile? _tileKills;
    private static InfiniHud.HudTile? _tilePlayers;
    private static readonly List<GameObject> _cardObjects = new();
    private static GameObject? _cardContainer;
    private static float _lastPanelH;

    private static readonly Color BgColor = new(0.04f, 0.045f, 0.055f, 0.96f);
    private static readonly Color AccentGold = new(1f, 0.78f, 0.32f, 1f);
    private static readonly Color AccentCyan = new(0.36f, 0.80f, 1f, 1f);
    private static readonly Color AccentRed = new(1f, 0.35f, 0.30f, 1f);
    private static readonly Color AccentGreen = new(0.40f, 0.92f, 0.55f, 1f);
    private static readonly Color LabelColor = new(0.48f, 0.54f, 0.60f);
    private static readonly Color CardBg = new(0.07f, 0.075f, 0.085f, 0.98f);
    private static readonly Color StatValue = new(0.92f, 0.94f, 0.96f);
    private static readonly Color DividerColor = new(0.14f, 0.16f, 0.18f, 0.7f);
    private static readonly Color BarBg = new(0.09f, 0.10f, 0.11f, 0.95f);
    private static readonly Color BarFill = new(0.40f, 0.92f, 0.55f, 0.6f);

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);
        _enabled = Config.Bind("EndScreenSummary", "Enabled", true, "Track end-of-level summary stats.");
        Log.Config("Enabled", _enabled.Value);
        _showModal = Config.Bind("EndScreenSummary", "ShowModal", true, "Show summary overlay in the shop after a level.");
        Log.Config("ShowModal", _showModal.Value);
        _modalAutoHide = Config.Bind("EndScreenSummary", "ModalAutoHideSeconds", 0f,
            new ConfigDescription("Seconds before auto-hide (0 = manual close).", new AcceptableValueRange<float>(0f, 120f)));
        Log.Config("ModalAutoHideSeconds", _modalAutoHide.Value);
        _reopenKey = Config.Bind("EndScreenSummary", "ReopenKey", new KeyboardShortcut(KeyCode.F8), "Key to reopen last summary.");
        Log.Config("ReopenKey", _reopenKey.Value);
        _levelStartTime = Time.time;

        new Harmony(PluginGuid).PatchAll(typeof(InfiniEndScreenSummaryPlugin).Assembly);
        InfiniRuntimeHost.RegisterUpdate(UpdateTick);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    private static void UpdateTick()
    {
        if (_enabled?.Value != true) return;

        if (_waitingForShop && _pendingSummary != null)
        {
            bool inShop;
            try { inShop = SemiFunc.RunIsShop(); }
            catch { inShop = false; }

            if (inShop)
            {
                _waitingForShop = false;
                _showInShopAt = Time.time + 1.0f;
                Log.Info("Arrived in shop, showing summary in 1s");
            }
        }

        if (_pendingSummary != null && _showInShopAt > 0 && Time.time >= _showInShopAt)
        {
            Log.Info("Displaying summary modal now");
            if (_showModal?.Value == true)
                ShowModal(_pendingSummary);
            _pendingSummary = null;
            _showInShopAt = 0;
        }

        if (_reopenKey?.Value.IsDown() == true && _lastSummary != null)
        {
            if (_modalVisible)
                HideModal();
            else
                ShowModal(_lastSummary);
        }
        if (_modalVisible && _modalHideAt > 0 && Time.time >= _modalHideAt)
            HideModal();
        if (_modalVisible && Input.GetKeyDown(KeyCode.Escape))
            HideModal();
    }

    internal static void OnLevelChanging(bool completedLevel, bool levelFailed)
    {
        if (_enabled?.Value != true) return;
        Log.Info($"OnLevelChanging: completed={completedLevel} failed={levelFailed} wasInLevel={_wasInLevel}");

        if ((completedLevel || levelFailed) && _wasInLevel)
        {
            var summary = Stats.Build(Time.time - _levelStartTime);
            _lastSummary = summary;
            _pendingSummary = summary;
            _waitingForShop = true;
            _showInShopAt = 0;
            Log.Info(FormatPlainText(summary).TrimEnd());
            Log.Info($"Level summary: players={summary.Players.Count} elapsed={FormatTime(summary.ElapsedSeconds)}");
        }
    }

    internal static void ResetLevel()
    {
        if (_enabled?.Value != true) return;

        bool enteringLevel;
        try
        {
            enteringLevel = SemiFunc.RunIsLevel() || SemiFunc.RunIsArena();
        }
        catch
        {
            enteringLevel = false;
        }

        Log.Info($"ResetLevel: enteringLevel={enteringLevel} (RunIsLevel or RunIsArena)");
        _wasInLevel = enteringLevel;
        if (!enteringLevel) return;

        Stats.Reset();
        _levelStartTime = Time.time;
        _lastDamagePlayer = null;
        PendingHurtColliderPlayer = null;
        RecordedValuables.Clear();
        DestroyedValuables.Clear();
        ValuableValues.Clear();
        ValuableOriginalValues.Clear();
        GrabberNameCache.Clear();
        ValuableGrabWeightCache.Clear();
        Log.Info("Level state reset");
    }

    /// <summary>
    /// Resolves the player who dealt damage to an enemy. Checks multiple sources:
    /// 1. PendingHurtColliderPlayer (set by HurtCollider.EnemyHurt patch — melee/weapon/trap damage)
    /// 2. onObjectHurtPlayer field on EnemyHealth (set by physics impact system — thrown objects)
    /// 3. _lastDamagePlayer fallback (last known attacker)
    /// </summary>
    private static string ResolveEnemyAttacker(EnemyHealth enemy)
    {
        if (PendingHurtColliderPlayer != null && PendingHurtColliderPlayer != "Unattributed")
            return PendingHurtColliderPlayer;

        if (EnemyHurtPlayerRef != null)
        {
            var objectHurtPlayer = GetPlayerId(EnemyHurtPlayerRef(enemy));
            if (objectHurtPlayer != "Unattributed")
                return objectHurtPlayer;
        }

        return _lastDamagePlayer ?? "Unattributed";
    }

    internal static void RecordEnemyDamage(EnemyHealth enemy, int damage)
    {
        if (_enabled?.Value != true || enemy == null) return;
        if (EnemyHealthCurrentRef == null) return;
        var playerId = ResolveEnemyAttacker(enemy);
        if (playerId == "Unattributed") return;
        var actual = Mathf.Min(Mathf.Max(0, damage), Mathf.Max(0, EnemyHealthCurrentRef(enemy)));
        Stats.AddEnemyDamage(playerId, actual);
        _lastDamagePlayer = playerId;
        Log.Debug($"Enemy damage: player={playerId} damage={actual}");
    }

    internal static void RecordEnemyDeath(EnemyHealth enemy)
    {
        if (_enabled?.Value != true || enemy == null) return;
        if (EnemyDeadRef == null) return;
        if (EnemyDeadRef(enemy)) return;
        var playerId = ResolveEnemyAttacker(enemy);
        if (playerId != "Unattributed")
        {
            Stats.AddKill(playerId);
            Log.Info($"Enemy killed: player={playerId}");
        }
    }

    internal static void SetPendingHurtColliderPlayer(HurtCollider hurtCollider)
    {
        if (_enabled?.Value != true || hurtCollider == null) return;
        if (HurtColliderPlayerRef == null) return;
        var avatar = HurtColliderPlayerRef(hurtCollider);
        PendingHurtColliderPlayer = GetPlayerId(avatar);
    }

    internal static void RecordPlayerDamage(PlayerHealth health, int damage)
    {
        if (_enabled?.Value != true || health == null) return;
        if (PlayerAvatarRef == null) return;
        var playerId = GetPlayerId(PlayerAvatarRef(health));
        Stats.AddDamageTaken(playerId, damage);
        Log.Debug($"Player damage taken: player={playerId} damage={damage}");
    }

    internal static void RecordPlayerDeath(PlayerAvatar avatar)
    {
        if (_enabled?.Value != true) return;
        var playerId = GetPlayerId(avatar);
        Stats.AddDeath(playerId);
        Log.Info($"Player died: player={playerId}");
    }

    internal static void RecordValueLost(PhysGrabObjectImpactDetector detector, float valueLost)
    {
        if (_enabled?.Value != true || detector == null || !detector.isValuable) return;
        if (ImpactPhysGrabRef == null) return;
        var grab = ImpactPhysGrabRef(detector);
        GetGrabberPlayerId(grab);
    }

    internal static void RecordDestroyedValuable(PhysGrabObject obj)
    {
        if (_enabled?.Value != true || obj == null) return;
        var valuable = obj.GetComponent<ValuableObject>();
        if (valuable == null) return;
        var id = valuable.GetInstanceID();
        if (RecordedValuables.Contains(id)) return;
        if (!DestroyedValuables.Add(id)) return;
        if (!ValuableOriginalValues.TryGetValue(id, out var originalValue) || originalValue <= 0) return;
        var playerId = GetGrabberPlayerId(obj);
        Stats.AddValueLost(playerId, originalValue);
        Log.Debug($"Valuable destroyed: player={playerId} originalValue={originalValue}");
    }

    internal static void TrackValuable(ValuableObject valuable)
    {
        if (_enabled?.Value != true || valuable == null) return;
        if (DollarValueCurrentRef == null) return;
        var value = Mathf.RoundToInt(DollarValueCurrentRef(valuable));
        var id = valuable.GetInstanceID();
        if (!ValuableOriginalValues.ContainsKey(id))
            ValuableOriginalValues[id] = value;
        ValuableValues[id] = value;

        SnapshotGrabWeights(valuable, id);

        Log.Debug($"Valuable tracked: id={id} value={value}");
    }

    private static void SnapshotGrabWeights(ValuableObject valuable, int id)
    {
        if (PlayerGrabbedTimeRef == null || GrabberAvatarRef == null) return;
        try
        {
            var snapDict = new Dictionary<string, float>(StringComparer.Ordinal);

            void MergeGrabberDict(Dictionary<PhysGrabber, float>? dict)
            {
                if (dict == null) return;
                foreach (var pair in dict)
                {
                    if (pair.Key == null) continue;
                    var avatar = GrabberAvatarRef!(pair.Key);
                    var playerId = GetPlayerId(avatar);
                    if (playerId == "Unattributed") continue;
                    GrabberNameCache[pair.Key.GetInstanceID()] = playerId;
                    if (snapDict.TryGetValue(playerId, out var existing))
                        snapDict[playerId] = Math.Max(existing, pair.Value);
                    else
                        snapDict[playerId] = pair.Value;
                }
            }

            MergeGrabberDict(PlayerGrabbedTimeRef(valuable));

            if (CartSnapshotsRef != null)
            {
                var cartSnapshots = CartSnapshotsRef(valuable);
                if (cartSnapshots != null)
                {
                    foreach (var entry in cartSnapshots)
                    {
                        MergeGrabberDict(entry.Value);
                    }
                }
            }

            if (snapDict.Count > 0)
                ValuableGrabWeightCache[id] = snapDict;
        }
        catch (Exception ex)
        {
            Log.Debug($"SnapshotGrabWeights failed for id={id}: {ex.Message}");
        }
    }

    internal static void RecordValuableExtracted(ValuableObject valuable)
    {
        if (_enabled?.Value != true || valuable == null) return;
        if (DollarValueCurrentRef == null || PlayerGrabbedTimeRef == null) return;
        var id = valuable.GetInstanceID();
        if (!RecordedValuables.Add(id)) return;
        var value = Mathf.RoundToInt(DollarValueCurrentRef(valuable));
        var weights = GetValuableWeights(valuable).ToList();
        var shares = AllocateByWeights(weights, value);
        foreach (var share in shares)
        {
            Stats.AddValueExtracted(share.Key, share.Value);
            Log.Info($"Value extracted: player={share.Key} share={share.Value} totalValue={value}");
        }

        if (ValuableOriginalValues.TryGetValue(id, out var originalValue))
        {
            var damageLost = originalValue - value;
            if (damageLost > 0)
            {
                var lostShares = AllocateByWeights(weights, damageLost);
                foreach (var share in lostShares)
                {
                    Stats.AddValueLost(share.Key, share.Value);
                    Log.Info($"Value lost (damage): player={share.Key} share={share.Value} original={originalValue} extracted={value}");
                }
            }
        }
    }

    private static void HideModal()
    {
        _modalVisible = false;
        _panel?.SetVisible(false);
    }

    private static void ShowModal(Summary summary)
    {
        _lastSummary = summary;
        _modalVisible = true;
        var autoHide = Mathf.Max(0, _modalAutoHide?.Value ?? 0);
        _modalHideAt = autoHide <= 0 ? 0 : Time.time + autoHide;

        RebuildPanel(summary.Players.Count);
        if (_panel == null) return;

        var realPlayers = summary.Players.Where(p => p.Id != "Unattributed").ToList();
        _tileTime?.SetValue(FormatTime(summary.ElapsedSeconds));
        _tileExtracted?.SetValue(FormatCurrency(realPlayers.Sum(p => Math.Max(0, p.ValueExtracted))));
        _tileLost?.SetValue(FormatCurrency(realPlayers.Sum(p => Math.Max(0, p.ValueLost))));
        _tileKills?.SetValue(realPlayers.Sum(p => Math.Max(0, p.Kills)).ToString(CultureInfo.InvariantCulture));
        _tilePlayers?.SetValue(realPlayers.Count.ToString(CultureInfo.InvariantCulture));

        PopulatePlayerCards(summary);
        _panel.SetVisible(true);
    }

    private static int _lastPlayerCount;

    private static void RebuildPanel(int playerCount)
    {
        if (_panel != null && _panel.Root != null && _lastPlayerCount == playerCount) return;

        if (_panel?.Root != null)
            UnityEngine.Object.Destroy(_panel.Root);
        _panel = null;
        _cardContainer = null;
        _lastPlayerCount = playerCount;

        const float panelW = 640f;
        const float headerH = 82f;
        const float tableHeaderH = 18f;
        const float rowH = 28f;
        const float rowGap = 2f;
        const float footerH = 22f;
        const float padding = 20f;

        int rowCount = Math.Max(1, playerCount);
        float tableH = tableHeaderH + rowCount * (rowH + rowGap);
        float panelH = headerH + tableH + footerH + padding;
        _lastPanelH = panelH;

        _panel = InfiniHud.CreatePanelWithBackground(
            "EndSummary", HudAnchor.Center,
            new Vector2(panelW, panelH), Vector2.zero,
            BgColor, AccentGold, HudAccentEdge.Top, 2f);
        if (_panel == null) return;

        float titleY = panelH / 2f - 18f;
        InfiniHud.CreateText(_panel, "Title", "RUN REPORT", 18, AccentGold,
            TextAlignmentOptions.Left, new Vector2(160f, 22f), new Vector2(-panelW / 2f + padding, titleY));

        float statsY = panelH / 2f - 50f;
        float statsStartX = -panelW / 2f + padding;
        float statW = (panelW - padding * 2) / 5f;
        _tileTime = CreateInlineStat(_panel, "Time", "TIME", "—", AccentCyan, statsStartX, statsY, statW);
        _tileExtracted = CreateInlineStat(_panel, "Extracted", "EXTRACTED", "—", AccentGreen, statsStartX + statW, statsY, statW);
        _tileLost = CreateInlineStat(_panel, "Lost", "LOST", "—", AccentRed, statsStartX + statW * 2, statsY, statW);
        _tileKills = CreateInlineStat(_panel, "Kills", "KILLS", "—", AccentCyan, statsStartX + statW * 3, statsY, statW);
        _tilePlayers = CreateInlineStat(_panel, "Crew", "CREW", "—", AccentGold, statsStartX + statW * 4, statsY, statW);

        float divY = panelH / 2f - headerH;
        InfiniHud.CreateImage(_panel, "HeaderDivider", DividerColor,
            new Vector2(panelW - padding * 2, 1f), new Vector2(0f, divY));

        _cardContainer = InfiniHud.CreateGroup(_panel, "Table",
            new Vector2(panelW, panelH), Vector2.zero);

        var reopenKeyName = _reopenKey?.Value.MainKey.ToString() ?? "F8";
        InfiniHud.CreateText(_panel, "CloseHint", $"{reopenKeyName} toggle  |  ESC close", 9,
            new Color(0.40f, 0.44f, 0.48f), TextAlignmentOptions.Center,
            new Vector2(200f, 12f), new Vector2(0f, -panelH / 2f + 8f));

        _panel.SetVisible(false);
        Log.Debug($"EndSummary panel created (players={playerCount} h={panelH})");
    }

    private static InfiniHud.HudTile CreateInlineStat(InfiniHud.HudPanel panel, string name, string label, string value, Color accentColor, float x, float y, float width)
    {
        return InfiniHud.CreateTile(panel, name, width - 4f, 32f,
            new Vector2(x + (width - 4f) / 2f, y), accentColor, label,
            new Color(0f, 0f, 0f, 0f), 9, 14);
    }

    private static readonly float[] ColX = { 0f, 140f, 250f, 340f, 410f, 490f, 560f };
    private static readonly float[] ColW = { 136f, 106f, 86f, 66f, 76f, 66f, 46f };
    private static readonly string[] ColHeaders = { "PLAYER", "EXTRACTED", "LOST", "KILLS", "DAMAGE", "TAKEN", "DEATHS" };

    private static void PopulatePlayerCards(Summary summary)
    {
        if (_cardContainer == null) return;

        foreach (var card in _cardObjects)
        {
            if (card != null) UnityEngine.Object.Destroy(card);
        }
        _cardObjects.Clear();

        var sorted = summary.Players
            .OrderBy(p => p.Id == "Unattributed" ? 1 : 0)
            .ThenByDescending(p => p.ValueExtracted)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList();

        var totalExtracted = sorted.Where(p => p.Id != "Unattributed").Sum(p => Math.Max(0, p.ValueExtracted));

        const float headerH = 82f;
        const float padding = 20f;
        const float tableHeaderH = 18f;
        const float rowH = 28f;
        const float rowGap = 2f;
        const float panelW = 640f;
        float tableLeft = -panelW / 2f + padding;
        float tableW = panelW - padding * 2;
        float tableTop = _lastPanelH / 2f - headerH - 4f;

        float hdrY = tableTop - tableHeaderH / 2f;
        for (int c = 0; c < ColHeaders.Length; c++)
        {
            var alignment = c == 0 ? TextAlignmentOptions.Left : TextAlignmentOptions.Right;
            var hdrGo = CreateTableText(_cardContainer, $"Hdr{c}", ColHeaders[c], 8,
                new Color(0.50f, 0.56f, 0.62f), alignment,
                new Vector2(ColW[c], tableHeaderH),
                new Vector2(tableLeft + ColX[c], hdrY));
            _cardObjects.Add(hdrGo.gameObject);
        }

        var hdrDivGo = new GameObject("HdrDiv");
        hdrDivGo.transform.SetParent(_cardContainer.transform, false);
        var hdrDivRt = hdrDivGo.AddComponent<RectTransform>();
        hdrDivRt.anchorMin = new Vector2(0.5f, 0.5f);
        hdrDivRt.anchorMax = new Vector2(0.5f, 0.5f);
        hdrDivRt.sizeDelta = new Vector2(tableW, 1f);
        hdrDivRt.anchoredPosition = new Vector2(0f, tableTop - tableHeaderH);
        var hdrDivImg = hdrDivGo.AddComponent<Image>();
        hdrDivImg.sprite = CreateColorSprite(DividerColor);
        hdrDivImg.color = Color.white;
        hdrDivImg.raycastTarget = false;
        _cardObjects.Add(hdrDivGo);

        for (int i = 0; i < sorted.Count; i++)
        {
            var p = sorted[i];
            float rowY = tableTop - tableHeaderH - 4f - i * (rowH + rowGap) - rowH / 2f;
            float contribution = (totalExtracted > 0 && p.Id != "Unattributed")
                ? (float)Math.Max(0, p.ValueExtracted) / totalExtracted : 0f;

            var rowBgGo = new GameObject($"RowBg{i}");
            rowBgGo.transform.SetParent(_cardContainer.transform, false);
            var rowBgRt = rowBgGo.AddComponent<RectTransform>();
            rowBgRt.anchorMin = new Vector2(0.5f, 0.5f);
            rowBgRt.anchorMax = new Vector2(0.5f, 0.5f);
            rowBgRt.sizeDelta = new Vector2(tableW, rowH);
            rowBgRt.anchoredPosition = new Vector2(0f, rowY);
            var rowBgImg = rowBgGo.AddComponent<Image>();
            rowBgImg.sprite = CreateColorSprite(i % 2 == 0 ? CardBg : new Color(0.055f, 0.06f, 0.07f, 0.95f));
            rowBgImg.color = Color.white;
            rowBgImg.raycastTarget = false;
            _cardObjects.Add(rowBgGo);

            var isTopReal = i == 0 && p.Id != "Unattributed";

            var barW = ColW[0] - 4f;
            var barFillGo = new GameObject($"Bar{i}");
            barFillGo.transform.SetParent(_cardContainer.transform, false);
            var barFillRt = barFillGo.AddComponent<RectTransform>();
            barFillRt.anchorMin = new Vector2(0.5f, 0.5f);
            barFillRt.anchorMax = new Vector2(0.5f, 0.5f);
            barFillRt.pivot = new Vector2(0f, 0.5f);
            barFillRt.sizeDelta = new Vector2(barW * contribution, rowH);
            barFillRt.anchoredPosition = new Vector2(tableLeft, rowY);
            var barFillImg = barFillGo.AddComponent<Image>();
            var barColor = isTopReal
                ? new Color(AccentGold.r, AccentGold.g, AccentGold.b, 0.12f)
                : new Color(AccentCyan.r, AccentCyan.g, AccentCyan.b, 0.08f);
            barFillImg.sprite = CreateColorSprite(barColor);
            barFillImg.color = Color.white;
            barFillImg.raycastTarget = false;
            _cardObjects.Add(barFillGo);

            var nameColor = p.Id == "Unattributed" ? LabelColor : isTopReal ? AccentGold : Color.white;
            var nameGo = CreateTableText(_cardContainer, $"Name{i}", p.Id, 11, nameColor,
                TextAlignmentOptions.Left, new Vector2(ColW[0], rowH),
                new Vector2(tableLeft + ColX[0], rowY));
            _cardObjects.Add(nameGo.gameObject);

            var extGo = CreateTableText(_cardContainer, $"Ext{i}", FormatCurrency(p.ValueExtracted), 11, AccentGreen,
                TextAlignmentOptions.Right, new Vector2(ColW[1], rowH),
                new Vector2(tableLeft + ColX[1], rowY));
            _cardObjects.Add(extGo.gameObject);

            var lostColor = p.ValueLost > 0 ? AccentRed : LabelColor;
            var lostText = p.ValueLost > 0 ? $"-{FormatCurrency(p.ValueLost)}" : "—";
            var lostGo = CreateTableText(_cardContainer, $"Lost{i}", lostText, 11, lostColor,
                TextAlignmentOptions.Right, new Vector2(ColW[2], rowH),
                new Vector2(tableLeft + ColX[2], rowY));
            _cardObjects.Add(lostGo.gameObject);

            var killsGo = CreateTableText(_cardContainer, $"Kills{i}", p.Kills.ToString(CultureInfo.InvariantCulture), 11, StatValue,
                TextAlignmentOptions.Right, new Vector2(ColW[3], rowH),
                new Vector2(tableLeft + ColX[3], rowY));
            _cardObjects.Add(killsGo.gameObject);

            var dmgGo = CreateTableText(_cardContainer, $"Dmg{i}", p.EnemyDamage.ToString(CultureInfo.InvariantCulture), 11, LabelColor,
                TextAlignmentOptions.Right, new Vector2(ColW[4], rowH),
                new Vector2(tableLeft + ColX[4], rowY));
            _cardObjects.Add(dmgGo.gameObject);

            var takenGo = CreateTableText(_cardContainer, $"Taken{i}", p.DamageTaken.ToString(CultureInfo.InvariantCulture), 11, LabelColor,
                TextAlignmentOptions.Right, new Vector2(ColW[5], rowH),
                new Vector2(tableLeft + ColX[5], rowY));
            _cardObjects.Add(takenGo.gameObject);

            var deathColor = p.Deaths > 0 ? AccentRed : LabelColor;
            var deathGo = CreateTableText(_cardContainer, $"Deaths{i}", p.Deaths.ToString(CultureInfo.InvariantCulture), 11, deathColor,
                TextAlignmentOptions.Right, new Vector2(ColW[6], rowH),
                new Vector2(tableLeft + ColX[6], rowY));
            _cardObjects.Add(deathGo.gameObject);
        }
    }

    private static TextMeshProUGUI CreateTableText(
        GameObject parent, string name, string text,
        int fontSize, Color color, TextAlignmentOptions alignment,
        Vector2 size, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        var font = InfiniHud.GetGameFont();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Sprite CreateColorSprite(Color color)
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    internal static string GetPlayerId(PlayerAvatar? avatar)
    {
        if (avatar == null || PlayerNameRef == null || SteamIdRef == null) return "Unattributed";
        var name = PlayerNameRef(avatar);
        if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
        var steam = SteamIdRef(avatar);
        return string.IsNullOrWhiteSpace(steam) ? "Unattributed" : steam.Trim();
    }

    private static string GetGrabberPlayerId(PhysGrabObject? grab)
    {
        if (grab == null || LastPlayerGrabbingRef == null) return "Unattributed";
        var id = grab.GetInstanceID();
        var avatar = LastPlayerGrabbingRef(grab);
        var playerId = GetPlayerId(avatar);
        if (playerId != "Unattributed")
        {
            GrabberNameCache[id] = playerId;
            return playerId;
        }
        return GrabberNameCache.TryGetValue(id, out var cached) ? cached : "Unattributed";
    }

    private static IEnumerable<KeyValuePair<string, float>> GetValuableWeights(ValuableObject valuable)
    {
        if (ValuableImpactRef == null || CurrentCartRef == null || CartSnapshotsRef == null || PlayerGrabbedTimeRef == null)
            return Array.Empty<KeyValuePair<string, float>>();
        var impact = ValuableImpactRef(valuable);
        var cart = impact == null ? null : CurrentCartRef(impact);
        var cartSnapshots = CartSnapshotsRef(valuable);

        Dictionary<PhysGrabber, float>? liveSource = null;

        if (cartSnapshots != null && cartSnapshots.Count > 0)
        {
            if (cart != null && cartSnapshots.TryGetValue(cart, out var currentCartWeights) && currentCartWeights != null)
            {
                liveSource = currentCartWeights;
            }
            else
            {
                float bestTotal = 0f;
                foreach (var entry in cartSnapshots)
                {
                    if (entry.Value == null) continue;
                    float total = 0f;
                    foreach (var t in entry.Value.Values) total += t;
                    if (total > bestTotal)
                    {
                        bestTotal = total;
                        liveSource = entry.Value;
                    }
                }
            }
        }

        liveSource ??= PlayerGrabbedTimeRef(valuable);
        if (liveSource == null || liveSource.Count == 0)
        {
            var id = valuable.GetInstanceID();
            if (ValuableGrabWeightCache.TryGetValue(id, out var cached) && cached.Count > 0)
                return cached.Select(kv => new KeyValuePair<string, float>(kv.Key, kv.Value));
            return Array.Empty<KeyValuePair<string, float>>();
        }

        return MergeWithCachedWeights(valuable.GetInstanceID(), liveSource);
    }

    private static IEnumerable<KeyValuePair<string, float>> MergeWithCachedWeights(int valuableId, Dictionary<PhysGrabber, float> liveWeights)
    {
        var resolved = new Dictionary<string, float>(StringComparer.Ordinal);

        foreach (var pair in liveWeights)
        {
            if (pair.Key == null) continue;
            var avatar = GrabberAvatarRef == null ? null : GrabberAvatarRef(pair.Key);
            var id = GetPlayerId(avatar);
            if (id != "Unattributed")
                GrabberNameCache[pair.Key.GetInstanceID()] = id;
            if (resolved.TryGetValue(id, out var existing))
                resolved[id] = existing + pair.Value;
            else
                resolved[id] = pair.Value;
        }

        if (ValuableGrabWeightCache.TryGetValue(valuableId, out var cached))
        {
            foreach (var kv in cached)
            {
                if (kv.Key == "Unattributed") continue;
                if (!resolved.ContainsKey(kv.Key))
                    resolved[kv.Key] = kv.Value;
            }
        }

        return resolved.Select(kv => new KeyValuePair<string, float>(kv.Key, kv.Value));
    }

    private static IReadOnlyList<KeyValuePair<string, int>> AllocateByWeights(IEnumerable<KeyValuePair<string, float>> playerWeights, int totalValue)
    {
        if (totalValue <= 0) return Array.Empty<KeyValuePair<string, int>>();
        var groups = playerWeights
            .GroupBy(p => NormalizeId(p.Key), StringComparer.Ordinal)
            .Select(g => new { Id = g.Key, Weight = g.Sum(p => Math.Max(0, p.Value)) })
            .Where(g => g.Weight > 0)
            .OrderBy(g => g.Id, StringComparer.Ordinal)
            .ToArray();
        if (groups.Length == 0) return Array.Empty<KeyValuePair<string, int>>();
        var totalWeight = groups.Sum(g => g.Weight);
        var results = new List<KeyValuePair<string, int>>(groups.Length);
        var allocated = 0;
        var remainders = new List<(string id, int value, double remainder)>();
        foreach (var g in groups)
        {
            var exact = totalValue * (g.Weight / totalWeight);
            var floor = (int)Math.Floor(exact);
            allocated += floor;
            remainders.Add((g.Id, floor, exact - floor));
        }
        var leftover = totalValue - allocated;
        foreach (var r in remainders.OrderByDescending(x => x.remainder).ThenBy(x => x.id, StringComparer.Ordinal))
        {
            if (leftover <= 0) break;
            remainders[remainders.IndexOf(r)] = (r.id, r.value + 1, r.remainder);
            leftover--;
        }
        foreach (var r in remainders)
            if (r.value > 0) results.Add(new KeyValuePair<string, int>(r.id, r.value));
        return results;
    }

    private static string NormalizeId(string id) => string.IsNullOrWhiteSpace(id) ? "Unattributed" : id.Trim();

    private static string FormatCurrency(int v) => "$" + Math.Max(0, v).ToString("N0", CultureInfo.InvariantCulture);
    private static string FormatTime(float s) { var t = (int)Math.Floor(Math.Max(0, s)); return $"{t / 60:00}:{t % 60:00}"; }

    private static string FormatPlainText(Summary summary)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Level Summary - Time: {FormatTime(summary.ElapsedSeconds)}");
        foreach (var p in summary.Players)
            sb.AppendLine($"  {p.Id}: kills={p.Kills} dmg={p.EnemyDamage} val=${p.ValueExtracted} lost=${p.ValueLost} deaths={p.Deaths} taken={p.DamageTaken}");
        return sb.ToString();
    }

    internal sealed class PlayerStats
    {
        public string Id = "";
        public int Kills;
        public int EnemyDamage;
        public int ValueExtracted;
        public int ValueLost;
        public int Deaths;
        public int DamageTaken;
    }

    internal sealed class Summary
    {
        public float ElapsedSeconds;
        public List<PlayerStats> Players = new();
    }

    private sealed class Tracker
    {
        private readonly Dictionary<string, PlayerStats> _players = new();

        public void AddEnemyDamage(string id, int dmg) => Get(id).EnemyDamage += Math.Max(0, dmg);
        public void AddKill(string id) => Get(id).Kills++;
        public void AddValueExtracted(string id, int val) => Get(id).ValueExtracted += Math.Max(0, val);
        public void AddValueLost(string id, int val) => Get(id).ValueLost += Math.Max(0, val);
        public void AddDeath(string id) => Get(id).Deaths++;
        public void AddDamageTaken(string id, int dmg) => Get(id).DamageTaken += Math.Max(0, dmg);
        public void Reset() => _players.Clear();

        public Summary Build(float elapsed) => new()
        {
            ElapsedSeconds = elapsed,
            Players = _players.Values.OrderBy(p => p.Id, StringComparer.Ordinal).ToList()
        };

        private PlayerStats Get(string id)
        {
            var key = NormalizeId(id);
            if (!_players.TryGetValue(key, out var p))
            {
                p = new PlayerStats { Id = key };
                _players[key] = p;
            }
            return p;
        }
    }
}
