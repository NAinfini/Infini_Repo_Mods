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

    private static Summary? _lastSummary;
    private static Summary? _pendingSummary;
    private static bool _modalVisible;
    private static float _modalHideAt;

    // Standalone overlay canvas (survives scene loads)
    private static GameObject? _canvasRoot;
    private static GameObject? _panelRoot;
    private static TMP_FontAsset? _cachedFont;
    // Tile value texts
    private static TextMeshProUGUI? _tileTimeValue;
    private static TextMeshProUGUI? _tileExtractedValue;
    private static TextMeshProUGUI? _tileLostValue;
    private static TextMeshProUGUI? _tileKillsValue;
    private static TextMeshProUGUI? _tilePlayersValue;
    // Player row texts
    private static readonly List<TextMeshProUGUI[]> _playerRows = new();
    private static GameObject? _rowContainer;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);
        _enabled = Config.Bind("EndScreenSummary", "Enabled", true, "Track end-of-level summary stats.");
        Log.Config("Enabled", _enabled.Value);
        _showModal = Config.Bind("EndScreenSummary", "ShowModal", true, "Show summary overlay when a level ends.");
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
        if (_pendingSummary != null)
        {
            ShowModal(_pendingSummary);
            _pendingSummary = null;
        }
        if (_reopenKey?.Value.IsDown() == true && _lastSummary != null)
            ShowModal(_lastSummary);
        if (_modalVisible && _modalHideAt > 0 && Time.time >= _modalHideAt)
            HideModal();
        if (_modalVisible && _reopenKey?.Value.IsDown() == false && Input.GetKeyDown(KeyCode.Escape))
            HideModal();
    }

    internal static void ResetLevel()
    {
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("ResetLevel.disabled", "ResetLevel skipped: mod disabled");
            return;
        }
        Stats.Reset();
        _levelStartTime = Time.time;
        _lastDamagePlayer = null;
        RecordedValuables.Clear();
        DestroyedValuables.Clear();
        ValuableValues.Clear();
        Log.Info("Level state reset");
    }

    internal static void RecordEnemyDamage(EnemyHealth enemy, int damage)
    {
        if (_enabled?.Value != true || enemy == null)
        {
            Log.DebugOnce("RecordEnemyDamage.disabled", "RecordEnemyDamage skipped: mod disabled or null enemy");
            return;
        }
        if (EnemyHurtPlayerRef == null || EnemyHealthCurrentRef == null) return;
        var playerId = GetPlayerId(EnemyHurtPlayerRef(enemy));
        if (playerId == "unknown") return;
        var actual = Mathf.Min(Mathf.Max(0, damage), Mathf.Max(0, EnemyHealthCurrentRef(enemy)));
        Stats.AddEnemyDamage(playerId, actual);
        _lastDamagePlayer = playerId;
        Log.Debug($"Enemy damage: player={playerId} damage={actual}");
    }

    internal static void RecordEnemyDeath(EnemyHealth enemy)
    {
        if (_enabled?.Value != true || enemy == null)
        {
            Log.DebugOnce("RecordEnemyDeath.disabled", "RecordEnemyDeath skipped: mod disabled or null enemy");
            return;
        }
        if (EnemyDeadRef == null || EnemyHurtPlayerRef == null) return;
        if (EnemyDeadRef(enemy)) return;
        var playerId = GetPlayerId(EnemyHurtPlayerRef(enemy));
        if (playerId == "unknown") playerId = _lastDamagePlayer ?? "unknown";
        if (playerId != "unknown")
        {
            Stats.AddKill(playerId);
            Log.Info($"Enemy killed: player={playerId}");
        }
    }

    internal static void RecordPlayerDamage(PlayerHealth health, int damage)
    {
        if (_enabled?.Value != true || health == null)
        {
            Log.DebugOnce("RecordPlayerDamage.disabled", "RecordPlayerDamage skipped: mod disabled or null health");
            return;
        }
        if (PlayerAvatarRef == null) return;
        var playerId = GetPlayerId(PlayerAvatarRef(health));
        Stats.AddDamageTaken(playerId, damage);
        Log.Debug($"Player damage taken: player={playerId} damage={damage}");
    }

    internal static void RecordPlayerDeath(PlayerAvatar avatar)
    {
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("RecordPlayerDeath.disabled", "RecordPlayerDeath skipped: mod disabled");
            return;
        }
        var playerId = GetPlayerId(avatar);
        Stats.AddDeath(playerId);
        Log.Info($"Player died: player={playerId}");
    }

    internal static void RecordValueLost(PhysGrabObjectImpactDetector detector, float valueLost)
    {
        if (_enabled?.Value != true || detector == null || !detector.isValuable)
        {
            Log.DebugOnce("RecordValueLost.disabled", "RecordValueLost skipped: mod disabled, null detector, or not valuable");
            return;
        }
        if (ImpactPhysGrabRef == null || LastPlayerGrabbingRef == null) return;
        var grab = ImpactPhysGrabRef(detector);
        var playerId = GetPlayerId(grab == null ? null : LastPlayerGrabbingRef(grab));
        if (grab != null) DestroyedValuables.Add(grab.GetInstanceID());
        var lost = Mathf.RoundToInt(valueLost);
        Stats.AddValueLost(playerId, lost);
        Log.Debug($"Value lost (break): player={playerId} valueLost={lost}");
    }

    internal static void RecordDestroyedValuable(PhysGrabObject obj)
    {
        if (_enabled?.Value != true || obj == null)
        {
            Log.DebugOnce("RecordDestroyedValuable.disabled", "RecordDestroyedValuable skipped: mod disabled or null obj");
            return;
        }
        var id = obj.GetInstanceID();
        if (!ValuableValues.TryGetValue(id, out var value) || value <= 0) return;
        if (!DestroyedValuables.Add(id)) return;
        var playerId = GetPlayerId(LastPlayerGrabbingRef == null ? null : LastPlayerGrabbingRef(obj));
        Stats.AddValueLost(playerId, value);
        Log.Debug($"Valuable destroyed: player={playerId} value={value}");
    }

    internal static void TrackValuable(ValuableObject valuable)
    {
        if (_enabled?.Value != true || valuable == null)
        {
            Log.DebugOnce("TrackValuable.disabled", "TrackValuable skipped: mod disabled or null valuable");
            return;
        }
        if (DollarValueCurrentRef == null) return;
        var value = Mathf.RoundToInt(DollarValueCurrentRef(valuable));
        ValuableValues[valuable.GetInstanceID()] = value;
        Log.Debug($"Valuable tracked: id={valuable.GetInstanceID()} value={value}");
    }

    internal static void RecordValuableExtracted(ValuableObject valuable)
    {
        if (_enabled?.Value != true || valuable == null)
        {
            Log.DebugOnce("RecordValuableExtracted.disabled", "RecordValuableExtracted skipped: mod disabled or null valuable");
            return;
        }
        if (DollarValueCurrentRef == null || PlayerGrabbedTimeRef == null) return;
        var id = valuable.GetInstanceID();
        if (!RecordedValuables.Add(id)) return;
        var value = Mathf.RoundToInt(DollarValueCurrentRef(valuable));
        var weights = GetValuableWeights(valuable);
        foreach (var share in AllocateByWeights(weights, value))
        {
            Stats.AddValueExtracted(share.Key, share.Value);
            Log.Info($"Value extracted: player={share.Key} share={share.Value} totalValue={value}");
        }
    }

    internal static void LogSummary()
    {
        if (_enabled?.Value != true) return;
        var summary = Stats.Build(Time.time - _levelStartTime);
        _lastSummary = summary;
        _pendingSummary = summary;
        var text = FormatPlainText(summary).TrimEnd();
        Log.Info(text);
        Log.Info($"Level summary: players={summary.Players.Count} elapsed={FormatTime(summary.ElapsedSeconds)}");
    }

    internal static bool ShouldLogSummary(bool completed, bool failed)
    {
        if (!completed && !failed) return false;
        try
        {
            return SemiFunc.RunIsLobby() || SemiFunc.RunIsShop() || SemiFunc.RunIsLevel() || SemiFunc.RunIsArena();
        }
        catch
        {
            return false;
        }
    }

    private static void HideModal()
    {
        _modalVisible = false;
        if (_panelRoot != null) _panelRoot.SetActive(false);
    }

    private static void ShowModal(Summary summary)
    {
        if (_showModal?.Value != true) return;
        _lastSummary = summary;
        _modalVisible = true;
        var autoHide = Mathf.Max(0, _modalAutoHide?.Value ?? 0);
        _modalHideAt = autoHide <= 0 ? 0 : Time.time + autoHide;

        EnsureCanvas();
        if (_panelRoot == null) return;

        if (_tileTimeValue != null) _tileTimeValue.text = FormatTime(summary.ElapsedSeconds);
        if (_tileExtractedValue != null) _tileExtractedValue.text = FormatCurrency(summary.Players.Sum(p => Math.Max(0, p.ValueExtracted)));
        if (_tileLostValue != null) _tileLostValue.text = FormatCurrency(summary.Players.Sum(p => Math.Max(0, p.ValueLost)));
        if (_tileKillsValue != null) _tileKillsValue.text = summary.Players.Sum(p => Math.Max(0, p.Kills)).ToString(CultureInfo.InvariantCulture);
        if (_tilePlayersValue != null) _tilePlayersValue.text = summary.Players.Count.ToString(CultureInfo.InvariantCulture);

        PopulatePlayerRows(summary);
        _panelRoot.SetActive(true);
    }

    private static TMP_FontAsset? FindGameFont()
    {
        if (_cachedFont != null) return _cachedFont;
        try
        {
            foreach (var canvas in UnityEngine.Object.FindObjectsOfType<Canvas>())
            {
                if (canvas.name != "Game Hud") continue;
                var taxHaul = canvas.transform.Find("Tax Haul");
                if (taxHaul == null) continue;
                var tmp = taxHaul.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                {
                    _cachedFont = tmp.font;
                    return _cachedFont;
                }
            }
            var anyTmp = UnityEngine.Object.FindObjectOfType<TextMeshProUGUI>();
            if (anyTmp != null) _cachedFont = anyTmp.font;
        }
        catch (Exception ex)
        {
            Log.Error("FindGameFont failed", ex);
        }
        return _cachedFont;
    }

    private static Sprite CreateColorSprite(Color color)
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    private static TextMeshProUGUI AddText(Transform parent, string name, string text, int fontSize, Color color,
        TextAlignmentOptions alignment, Vector2 size, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        var font = FindGameFont();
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

    private static Image AddImage(Transform parent, string name, Color color, Vector2 size, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var img = go.AddComponent<Image>();
        img.sprite = CreateColorSprite(color);
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    private static void EnsureCanvas()
    {
        if (_canvasRoot != null && _panelRoot != null) return;

        // Standalone overlay canvas — survives scene loads (like Empress ToolKit)
        _canvasRoot = new GameObject("InfiniEndSummaryCanvas");
        UnityEngine.Object.DontDestroyOnLoad(_canvasRoot);
        _canvasRoot.layer = LayerMask.NameToLayer("UI");
        var canvas = _canvasRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        _canvasRoot.AddComponent<CanvasScaler>();
        _canvasRoot.AddComponent<GraphicRaycaster>();

        // Center panel 800x560
        _panelRoot = new GameObject("Panel");
        _panelRoot.transform.SetParent(_canvasRoot.transform, false);
        var panelRt = _panelRoot.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.pivot = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(800f, 560f);
        panelRt.anchoredPosition = Vector2.zero;

        var panelT = _panelRoot.transform;

        // BG + accent
        AddImage(panelT, "BG", new Color(0.02f, 0.02f, 0.02f, 0.95f), new Vector2(800f, 560f), Vector2.zero);
        AddImage(panelT, "Accent", new Color(0.34f, 0.78f, 1f, 0.95f), new Vector2(4f, 560f), new Vector2(-398f, 0f));

        // Title + subtitle
        AddText(panelT, "Title", "Infini Run Report", 20, Color.white,
            TextAlignmentOptions.Left, new Vector2(760f, 28f), new Vector2(-370f, 254f));
        AddText(panelT, "Subtitle", "Level results and player stats.", 12,
            new Color(0.66f, 0.72f, 0.70f), TextAlignmentOptions.Left, new Vector2(760f, 18f), new Vector2(-370f, 232f));

        // 5 stat tiles
        var tileBlue = new Color(0.34f, 0.78f, 1f, 0.95f);
        var tileOrange = new Color(1f, 0.52f, 0.28f, 0.95f);
        var tileBg = new Color(0.07f, 0.07f, 0.07f, 0.98f);
        var labelColor = new Color(0.42f, 0.82f, 1f);
        const float tileW = 132f, tileH = 50f, tileGap = 8f, tileY = 188f;
        float tile0X = -(tileW * 2 + tileGap * 2 + tileW / 2f);

        for (int i = 0; i < 5; i++)
        {
            float cx = tile0X + i * (tileW + tileGap);
            string tileName = i switch { 0 => "Time", 1 => "Extracted", 2 => "Lost", 3 => "Kills", _ => "Players" };
            string tileLabel = i switch { 0 => "TIME", 1 => "EXTRACTED", 2 => "LOST", 3 => "KILLS", _ => "PLAYERS" };
            Color accentColor = i == 2 ? tileOrange : tileBlue;

            AddImage(panelT, $"{tileName}BG", tileBg, new Vector2(tileW, tileH), new Vector2(cx, tileY));
            AddImage(panelT, $"{tileName}Accent", accentColor, new Vector2(tileW, 3f), new Vector2(cx, tileY - tileH * 0.5f + 1.5f));
            AddText(panelT, $"{tileName}Label", tileLabel, 11, labelColor,
                TextAlignmentOptions.Left, new Vector2(tileW - 16f, 14f), new Vector2(cx - 4f, tileY + tileH * 0.5f - 14f));
            var valueText = AddText(panelT, $"{tileName}Value", "", 15, Color.white,
                TextAlignmentOptions.Left, new Vector2(tileW - 16f, 22f), new Vector2(cx - 4f, tileY - 5f));

            switch (i)
            {
                case 0: _tileTimeValue = valueText; break;
                case 1: _tileExtractedValue = valueText; break;
                case 2: _tileLostValue = valueText; break;
                case 3: _tileKillsValue = valueText; break;
                case 4: _tilePlayersValue = valueText; break;
            }
        }

        // Column headers
        const float headerY = 130f;
        AddText(panelT, "HdrPlayer",   "PLAYER",    11, labelColor, TextAlignmentOptions.Left, new Vector2(170f, 16f), new Vector2(-340f, headerY));
        AddText(panelT, "HdrValue",    "VALUE",     11, labelColor, TextAlignmentOptions.Left, new Vector2(92f,  16f), new Vector2(-166f, headerY));
        AddText(panelT, "HdrLost",     "LOST",      11, labelColor, TextAlignmentOptions.Left, new Vector2(78f,  16f), new Vector2(-70f,  headerY));
        AddText(panelT, "HdrKills",    "KILLS",     11, labelColor, TextAlignmentOptions.Left, new Vector2(52f,  16f), new Vector2(12f,   headerY));
        AddText(panelT, "HdrEnemyDmg", "ENEMY DMG", 11, labelColor, TextAlignmentOptions.Left, new Vector2(86f,  16f), new Vector2(68f,   headerY));
        AddText(panelT, "HdrTaken",    "TAKEN",     11, labelColor, TextAlignmentOptions.Left, new Vector2(70f,  16f), new Vector2(158f,  headerY));
        AddText(panelT, "HdrDeaths",   "DEATHS",    11, labelColor, TextAlignmentOptions.Left, new Vector2(60f,  16f), new Vector2(232f,  headerY));

        // Row container
        _rowContainer = new GameObject("RowContainer");
        _rowContainer.transform.SetParent(panelT, false);
        var rcRt = _rowContainer.AddComponent<RectTransform>();
        rcRt.anchorMin = new Vector2(0.5f, 0.5f);
        rcRt.anchorMax = new Vector2(0.5f, 0.5f);
        rcRt.pivot = new Vector2(0.5f, 0.5f);
        rcRt.sizeDelta = new Vector2(800f, 560f);
        rcRt.anchoredPosition = Vector2.zero;

        // Close hint
        var reopenKeyName = _reopenKey?.Value.MainKey.ToString() ?? "F8";
        AddText(panelT, "CloseHint", $"Press {reopenKeyName} or ESC to close", 11,
            new Color(0.66f, 0.72f, 0.70f), TextAlignmentOptions.Right, new Vector2(300f, 16f), new Vector2(250f, -254f));

        _panelRoot.SetActive(false);
        Log.Debug("Standalone EndSummary canvas created");
    }

    private static void PopulatePlayerRows(Summary summary)
    {
        if (_rowContainer == null) return;

        foreach (var rowTexts in _playerRows)
        {
            if (rowTexts.Length > 0 && rowTexts[0] != null)
            {
                var parent = rowTexts[0].transform.parent?.gameObject;
                if (parent != null) UnityEngine.Object.Destroy(parent);
            }
        }
        _playerRows.Clear();

        var rowBgColor = new Color(0.07f, 0.07f, 0.07f, 0.98f);
        var rowTextColor = new Color(0.9f, 0.94f, 0.92f);

        var sorted = summary.Players
            .OrderByDescending(p => p.ValueExtracted)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList();

        float startY = 108f;
        float rowHeight = 28f;

        for (int i = 0; i < sorted.Count; i++)
        {
            var p = sorted[i];
            float ry = startY - i * rowHeight;

            var rowGo = new GameObject($"Row{i}");
            rowGo.transform.SetParent(_rowContainer.transform, false);
            var rowRt = rowGo.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 0.5f);
            rowRt.anchorMax = new Vector2(0.5f, 0.5f);
            rowRt.pivot = new Vector2(0.5f, 0.5f);
            rowRt.sizeDelta = new Vector2(756f, rowHeight - 2f);
            rowRt.anchoredPosition = new Vector2(0f, ry);

            var rowImg = rowGo.AddComponent<Image>();
            rowImg.sprite = CreateColorSprite(rowBgColor);
            rowImg.color = Color.white;
            rowImg.raycastTarget = false;

            var colXs = new float[] { -340f, -166f, -70f, 12f, 68f, 158f, 232f };
            var colWidths = new float[] { 170f, 92f, 78f, 52f, 86f, 70f, 60f };
            var colTexts = new string[]
            {
                p.Id,
                FormatCurrency(p.ValueExtracted),
                FormatCurrency(p.ValueLost),
                p.Kills.ToString(CultureInfo.InvariantCulture),
                p.EnemyDamage.ToString("N0", CultureInfo.InvariantCulture),
                p.DamageTaken.ToString("N0", CultureInfo.InvariantCulture),
                p.Deaths.ToString(CultureInfo.InvariantCulture)
            };

            var rowTextsArr = new TextMeshProUGUI[7];
            for (int c = 0; c < 7; c++)
            {
                var cellGo = new GameObject($"Row{i}.Col{c}");
                cellGo.transform.SetParent(_rowContainer.transform, false);
                var cellRt = cellGo.AddComponent<RectTransform>();
                cellRt.anchorMin = new Vector2(0.5f, 0.5f);
                cellRt.anchorMax = new Vector2(0.5f, 0.5f);
                cellRt.pivot = new Vector2(0f, 0.5f);
                cellRt.sizeDelta = new Vector2(colWidths[c], rowHeight - 2f);
                cellRt.anchoredPosition = new Vector2(colXs[c], ry);

                var tmp = cellGo.AddComponent<TextMeshProUGUI>();
                var font = FindGameFont();
                if (font != null) tmp.font = font;
                tmp.text = colTexts[c];
                tmp.fontSize = 12;
                tmp.color = rowTextColor;
                tmp.alignment = TextAlignmentOptions.Left;
                tmp.enableWordWrapping = false;
                tmp.overflowMode = TextOverflowModes.Overflow;
                tmp.raycastTarget = false;
                rowTextsArr[c] = tmp;
            }
            _playerRows.Add(rowTextsArr);
        }
    }

    private static string GetPlayerId(PlayerAvatar? avatar)
    {
        if (avatar == null || PlayerNameRef == null || SteamIdRef == null) return "unknown";
        var name = PlayerNameRef(avatar);
        if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
        var steam = SteamIdRef(avatar);
        return string.IsNullOrWhiteSpace(steam) ? "unknown" : steam.Trim();
    }

    private static IEnumerable<KeyValuePair<string, float>> GetValuableWeights(ValuableObject valuable)
    {
        if (ValuableImpactRef == null || CurrentCartRef == null || CartSnapshotsRef == null || PlayerGrabbedTimeRef == null)
            return Array.Empty<KeyValuePair<string, float>>();
        var impact = ValuableImpactRef(valuable);
        var cart = impact == null ? null : CurrentCartRef(impact);
        var cartSnapshots = CartSnapshotsRef(valuable);
        if (cart != null && cartSnapshots != null && cartSnapshots.TryGetValue(cart, out var cartWeights) && cartWeights != null)
            return ConvertGrabberWeights(cartWeights);
        var grabbedTime = PlayerGrabbedTimeRef(valuable);
        return grabbedTime != null ? ConvertGrabberWeights(grabbedTime) : Array.Empty<KeyValuePair<string, float>>();
    }

    private static IEnumerable<KeyValuePair<string, float>> ConvertGrabberWeights(Dictionary<PhysGrabber, float> weights)
    {
        foreach (var pair in weights)
        {
            if (pair.Key == null) continue;
            var id = GetPlayerId(GrabberAvatarRef == null ? null : GrabberAvatarRef(pair.Key));
            yield return new KeyValuePair<string, float>(id, pair.Value);
        }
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

    private static string NormalizeId(string id) => string.IsNullOrWhiteSpace(id) ? "unknown" : id.Trim();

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

    private sealed class PlayerStats
    {
        public string Id = "";
        public int Kills;
        public int EnemyDamage;
        public int ValueExtracted;
        public int ValueLost;
        public int Deaths;
        public int DamageTaken;
    }

    private sealed class Summary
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
