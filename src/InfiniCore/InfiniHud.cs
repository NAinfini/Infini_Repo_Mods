using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InfiniCore;

/// <summary>Screen-space anchor position for HUD panels.</summary>
public enum HudAnchor
{
    TopLeft, TopCenter, TopRight,
    MiddleLeft, Center, MiddleRight,
    BottomLeft, BottomCenter, BottomRight
}

/// <summary>
/// Canvas-based HUD system that creates overlay panels, text, images, and composite elements
/// on top of the game's native <c>Game Hud</c> canvas. All elements are destroyed on scene load.
/// </summary>
public static class InfiniHud
{
    private static InfiniLog? _log;
    private static Canvas? _gameCanvas;
    private static TMP_FontAsset? _gameFont;
    private static GameObject? _root;
    private static GameObject? _ownedCanvas;
    private static bool _initPending = true;
    private static readonly List<HudPanel> Panels = new();

    private static InfiniLog Log => _log ??= InfiniCorePlugin.CreateLog("InfiniHud");

    /// <summary>Resets all HUD state. Called automatically on scene load — mods should not call this.</summary>
    public static void OnSceneLoaded()
    {
        Panels.Clear();
        if (_root != null)
        {
            UnityEngine.Object.Destroy(_root);
            _root = null;
        }
        if (_ownedCanvas != null)
        {
            UnityEngine.Object.Destroy(_ownedCanvas);
            _ownedCanvas = null;
        }
        _gameCanvas = null;
        _gameFont = null;
        _initPending = true;
    }

    private static bool TryInit()
    {
        if (!_initPending) return _root != null;

        if (_gameCanvas == null)
        {
            foreach (var canvas in UnityEngine.Object.FindObjectsOfType<Canvas>())
            {
                if (canvas.name == "Game Hud")
                {
                    _gameCanvas = canvas;
                    break;
                }
            }

            if (_gameCanvas == null)
            {
                foreach (var canvas in UnityEngine.Object.FindObjectsOfType<Canvas>())
                {
                    if (canvas.renderMode == RenderMode.ScreenSpaceOverlay && canvas.gameObject.activeInHierarchy)
                    {
                        _gameCanvas = canvas;
                        Log.Lifecycle($"Game Hud not found; using canvas '{canvas.name}'");
                        break;
                    }
                }
            }

            if (_gameCanvas == null)
            {
                var canvasGo = new GameObject("InfiniHud.Canvas");
                UnityEngine.Object.DontDestroyOnLoad(canvasGo);
                var canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
                _gameCanvas = canvas;
                _ownedCanvas = canvasGo;
                Log.Lifecycle("No game canvas found; created standalone overlay canvas");
            }
            else
            {
                Log.Lifecycle("Game Hud canvas found");
            }
        }

        if (_gameFont == null)
        {
            foreach (var tmp in UnityEngine.Object.FindObjectsOfType<TextMeshProUGUI>())
            {
                if (tmp.font != null)
                {
                    _gameFont = tmp.font;
                    break;
                }
            }
            if (_gameFont == null)
                Log.WarnOnce("font-fallback", "Game font not found; TMP will use built-in default");
        }

        var go = new GameObject("InfiniHud.Root");
        go.transform.SetParent(_gameCanvas.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        _root = go;
        _initPending = false;
        Log.Lifecycle("InfiniHud.Root created");
        return true;
    }

    // -------------------------------------------------------------------------
    // Core primitives
    // -------------------------------------------------------------------------

    /// <summary>
    /// Creates a new HUD panel anchored to a screen edge or corner.
    /// Returns <c>null</c> if the Game Hud canvas hasn't loaded yet.
    /// </summary>
    /// <param name="name">Unique panel name (used in GameObject hierarchy).</param>
    /// <param name="anchor">Screen position to anchor the panel to.</param>
    /// <param name="size">Panel size in pixels. Defaults to 200x100.</param>
    /// <param name="offset">Pixel offset from the anchor position.</param>
    public static HudPanel? CreatePanel(
        string name,
        HudAnchor anchor = HudAnchor.TopLeft,
        Vector2 size = default,
        Vector2 offset = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Panel name required", nameof(name));
        if (!TryInit()) return null;

        var go = new GameObject($"InfiniHud.{name}");
        go.transform.SetParent(_root!.transform, false);
        var rt = go.AddComponent<RectTransform>();
        ApplyAnchor(rt, anchor, size == default ? new Vector2(200, 100) : size, offset);

        var panel = new HudPanel(name, go);
        Panels.Add(panel);
        Log.Debug($"Panel created: {name} anchor={anchor}");
        return panel;
    }

    /// <summary>
    /// Adds a TextMeshPro text element to a panel. Uses the game's font if available.
    /// </summary>
    /// <param name="panel">Parent panel to attach to.</param>
    /// <param name="elementName">Name for the text GameObject.</param>
    /// <param name="initialText">Starting text content.</param>
    /// <param name="fontSize">Font size in points.</param>
    /// <param name="color">Text color. Defaults to white.</param>
    /// <param name="alignment">TMP alignment option.</param>
    /// <param name="size">Element size in pixels. Defaults to 200x30.</param>
    /// <param name="localPosition">Position relative to the panel center.</param>
    /// <returns>The TMP component for later updates, or <c>null</c> if the panel is invalid.</returns>
    public static TextMeshProUGUI? CreateText(
        HudPanel panel,
        string elementName,
        string initialText = "",
        int fontSize = 14,
        Color? color = null,
        TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft,
        Vector2 size = default,
        Vector2 localPosition = default)
    {
        if (panel?.Root == null) return null;

        var go = new GameObject($"InfiniHud.{panel.Name}.{elementName}");
        go.transform.SetParent(panel.Root.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size == default ? new Vector2(200, 30) : size;
        rt.anchoredPosition = localPosition;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (_gameFont != null) tmp.font = _gameFont;
        tmp.text = initialText;
        tmp.fontSize = fontSize;
        tmp.color = color ?? Color.white;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        return tmp;
    }

    /// <summary>
    /// Adds a solid-color rectangle image to a panel.
    /// </summary>
    /// <param name="panel">Parent panel.</param>
    /// <param name="elementName">Name for the image GameObject.</param>
    /// <param name="color">Fill color of the rectangle.</param>
    /// <param name="size">Image size in pixels. Defaults to 100x100.</param>
    /// <param name="localPosition">Position relative to the panel center.</param>
    /// <returns>The Image component, or <c>null</c> if the panel is invalid.</returns>
    public static Image? CreateImage(
        HudPanel panel,
        string elementName,
        Color color,
        Vector2 size = default,
        Vector2 localPosition = default)
    {
        if (panel?.Root == null) return null;

        var go = new GameObject($"InfiniHud.{panel.Name}.{elementName}");
        go.transform.SetParent(panel.Root.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size == default ? new Vector2(100, 100) : size;
        rt.anchoredPosition = localPosition;

        var img = go.AddComponent<Image>();
        img.sprite = CreateColorSprite(color);
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>Removes a panel and destroys its GameObject and all children.</summary>
    public static void DestroyPanel(HudPanel? panel)
    {
        if (panel == null) return;
        Panels.Remove(panel);
        if (panel.Root != null) UnityEngine.Object.Destroy(panel.Root);
        Log.Debug($"Panel destroyed: {panel.Name}");
    }

    /// <summary>Returns the game's TMP font asset, or <c>null</c> if not yet discovered.</summary>
    public static TMP_FontAsset? GetGameFont()
    {
        TryInit();
        return _gameFont;
    }

    /// <summary>Whether the HUD root has been initialized and is ready for panel creation.</summary>
    public static bool IsReady => !_initPending && _root != null;

    // -------------------------------------------------------------------------
    // Composite helpers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Creates a horizontal fill bar with left-edge pivot — suitable for health, stamina, or progress indicators.
    /// Update the fill amount with <see cref="SetBarFill"/>.
    /// </summary>
    /// <param name="panel">Parent panel.</param>
    /// <param name="elementName">Name for the bar GameObject.</param>
    /// <param name="color">Bar fill color.</param>
    /// <param name="maxSize">Full-width size of the bar when fill is 1.0.</param>
    /// <param name="leftEdgePosition">Position of the bar's left edge relative to the panel center.</param>
    /// <param name="initialFill">Starting fill ratio (0–1).</param>
    /// <returns>The Image component whose <c>sizeDelta.x</c> represents current fill.</returns>
    public static Image? CreateBar(
        HudPanel panel,
        string elementName,
        Color color,
        Vector2 maxSize,
        Vector2 leftEdgePosition,
        float initialFill = 0f)
    {
        if (panel?.Root == null) return null;

        var go = new GameObject($"InfiniHud.{panel.Name}.{elementName}");
        go.transform.SetParent(panel.Root.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(maxSize.x * Mathf.Clamp01(initialFill), maxSize.y);
        rt.anchoredPosition = leftEdgePosition;

        var img = go.AddComponent<Image>();
        img.sprite = CreateColorSprite(color);
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// Updates the width of a bar created by <see cref="CreateBar"/> to reflect a new fill ratio.
    /// </summary>
    /// <param name="barFill">The Image returned by <see cref="CreateBar"/>.</param>
    /// <param name="maxWidth">The bar's full width (same as <c>maxSize.x</c> passed to CreateBar).</param>
    /// <param name="normalized">Fill ratio from 0 (empty) to 1 (full).</param>
    public static void SetBarFill(Image? barFill, float maxWidth, float normalized)
    {
        if (barFill == null) return;
        var rt = barFill.rectTransform;
        rt.sizeDelta = new Vector2(maxWidth * Mathf.Clamp01(normalized), rt.sizeDelta.y);
    }

    /// <summary>
    /// Creates a composite tile with background, accent stripe, label, and value text.
    /// Useful for stat displays (e.g., "HEALTH: 85").
    /// </summary>
    /// <param name="panel">Parent panel.</param>
    /// <param name="name">Base name for child GameObjects.</param>
    /// <param name="width">Tile width in pixels.</param>
    /// <param name="height">Tile height in pixels.</param>
    /// <param name="position">Tile center position relative to the panel.</param>
    /// <param name="accentColor">Color of the bottom accent stripe.</param>
    /// <param name="labelText">Static label text (e.g., "HEALTH").</param>
    /// <param name="bgColor">Background color. Defaults to dark semi-transparent.</param>
    /// <param name="labelFontSize">Font size for the label.</param>
    /// <param name="valueFontSize">Font size for the value text.</param>
    public static HudTile CreateTile(
        HudPanel panel,
        string name,
        float width, float height,
        Vector2 position,
        Color accentColor,
        string labelText,
        Color? bgColor = null,
        int labelFontSize = 10,
        int valueFontSize = 15)
    {
        var bg = CreateImage(panel, $"{name}BG", bgColor ?? new Color(0.06f, 0.07f, 0.08f, 0.9f),
            new Vector2(width, height), position);

        var accentY = position.y - height * 0.5f + 1.5f;
        CreateImage(panel, $"{name}Accent", accentColor,
            new Vector2(width, 3f), new Vector2(position.x, accentY));

        var labelY = position.y + height * 0.5f - 14f;
        var label = CreateText(panel, $"{name}Label", labelText, labelFontSize,
            new Color(0.58f, 0.64f, 0.68f),
            TextAlignmentOptions.Left, new Vector2(width - 16f, 14f),
            new Vector2(position.x - 4f, labelY));

        var valueY = position.y - 5f;
        var value = CreateText(panel, $"{name}Value", "", valueFontSize, Color.white,
            TextAlignmentOptions.Left, new Vector2(width - 16f, 22f),
            new Vector2(position.x - 4f, valueY));

        return new HudTile(bg, label, value);
    }

    /// <summary>
    /// Creates an empty grouping container inside a panel. Child elements can be
    /// reparented into it with <see cref="ReparentTo"/> for collective show/hide.
    /// </summary>
    /// <param name="panel">Parent panel.</param>
    /// <param name="name">Group name.</param>
    /// <param name="size">Group rect size.</param>
    /// <param name="position">Position relative to the panel center.</param>
    public static GameObject? CreateGroup(HudPanel panel, string name, Vector2 size, Vector2 position)
    {
        if (panel?.Root == null) return null;

        var go = new GameObject($"InfiniHud.{panel.Name}.{name}");
        go.transform.SetParent(panel.Root.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        return go;
    }

    /// <summary>
    /// Moves one or more HUD elements under a group container, preserving world positions.
    /// </summary>
    /// <param name="group">Target parent created by <see cref="CreateGroup"/>.</param>
    /// <param name="elements">Components whose GameObjects should be reparented.</param>
    public static void ReparentTo(GameObject group, params Component?[] elements)
    {
        if (group == null) return;
        foreach (var element in elements)
        {
            if (element != null)
                element.transform.SetParent(group.transform, true);
        }
    }

    /// <summary>
    /// Creates a panel with a solid background and optional accent stripe on one edge.
    /// Combines <see cref="CreatePanel"/> + <see cref="CreateImage"/> into one call.
    /// </summary>
    /// <param name="name">Panel name.</param>
    /// <param name="anchor">Screen anchor position.</param>
    /// <param name="size">Panel size in pixels.</param>
    /// <param name="offset">Offset from anchor.</param>
    /// <param name="bgColor">Background fill color.</param>
    /// <param name="accentColor">Optional accent stripe color. Pass <c>null</c> to skip.</param>
    /// <param name="accentEdge">Which edge to place the accent on.</param>
    /// <param name="accentThickness">Accent stripe thickness in pixels.</param>
    public static HudPanel? CreatePanelWithBackground(
        string name,
        HudAnchor anchor,
        Vector2 size,
        Vector2 offset,
        Color bgColor,
        Color? accentColor = null,
        HudAccentEdge accentEdge = HudAccentEdge.Left,
        float accentThickness = 4f)
    {
        var panel = CreatePanel(name, anchor, size, offset);
        if (panel == null) return null;

        CreateImage(panel, "BG", bgColor, size, Vector2.zero);

        if (accentColor.HasValue)
        {
            Vector2 accentSize;
            Vector2 accentPos;
            switch (accentEdge)
            {
                case HudAccentEdge.Left:
                    accentSize = new Vector2(accentThickness, size.y);
                    accentPos = new Vector2(-size.x * 0.5f + accentThickness * 0.5f, 0f);
                    break;
                case HudAccentEdge.Right:
                    accentSize = new Vector2(accentThickness, size.y);
                    accentPos = new Vector2(size.x * 0.5f - accentThickness * 0.5f, 0f);
                    break;
                case HudAccentEdge.Top:
                    accentSize = new Vector2(size.x, accentThickness);
                    accentPos = new Vector2(0f, size.y * 0.5f - accentThickness * 0.5f);
                    break;
                case HudAccentEdge.Bottom:
                    accentSize = new Vector2(size.x, accentThickness);
                    accentPos = new Vector2(0f, -size.y * 0.5f + accentThickness * 0.5f);
                    break;
                default:
                    accentSize = Vector2.zero;
                    accentPos = Vector2.zero;
                    break;
            }
            CreateImage(panel, "Accent", accentColor.Value, accentSize, accentPos);
        }

        return panel;
    }

    /// <summary>
    /// Creates a pool of inactive components, ready to be activated on demand.
    /// </summary>
    /// <typeparam name="T">Component type to pool.</typeparam>
    /// <param name="count">Number of instances to pre-create.</param>
    /// <param name="factory">Factory that creates each instance by index. Return <c>null</c> to skip a slot.</param>
    public static List<T> CreatePool<T>(int count, Func<int, T?> factory) where T : Component
    {
        var pool = new List<T>(count);
        for (var i = 0; i < count; i++)
        {
            var item = factory(i);
            if (item == null) continue;
            item.gameObject.SetActive(false);
            pool.Add(item);
        }
        return pool;
    }

    // -------------------------------------------------------------------------
    // Internal helpers
    // -------------------------------------------------------------------------

    private static Sprite CreateColorSprite(Color color)
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    private static void ApplyAnchor(RectTransform rt, HudAnchor anchor, Vector2 size, Vector2 offset)
    {
        Vector2 anchorPos;
        Vector2 pivot;

        switch (anchor)
        {
            case HudAnchor.TopLeft:
                anchorPos = new Vector2(0, 1); pivot = new Vector2(0, 1); break;
            case HudAnchor.TopCenter:
                anchorPos = new Vector2(0.5f, 1); pivot = new Vector2(0.5f, 1); break;
            case HudAnchor.TopRight:
                anchorPos = new Vector2(1, 1); pivot = new Vector2(1, 1); break;
            case HudAnchor.MiddleLeft:
                anchorPos = new Vector2(0, 0.5f); pivot = new Vector2(0, 0.5f); break;
            case HudAnchor.Center:
                anchorPos = new Vector2(0.5f, 0.5f); pivot = new Vector2(0.5f, 0.5f); break;
            case HudAnchor.MiddleRight:
                anchorPos = new Vector2(1, 0.5f); pivot = new Vector2(1, 0.5f); break;
            case HudAnchor.BottomLeft:
                anchorPos = new Vector2(0, 0); pivot = new Vector2(0, 0); break;
            case HudAnchor.BottomCenter:
                anchorPos = new Vector2(0.5f, 0); pivot = new Vector2(0.5f, 0); break;
            case HudAnchor.BottomRight:
                anchorPos = new Vector2(1, 0); pivot = new Vector2(1, 0); break;
            default:
                anchorPos = Vector2.zero; pivot = Vector2.zero; break;
        }

        rt.anchorMin = anchorPos;
        rt.anchorMax = anchorPos;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = offset;
    }

    // -------------------------------------------------------------------------
    // Nested types
    // -------------------------------------------------------------------------

    /// <summary>
    /// A named container for HUD elements. Supports show/hide and resize.
    /// Obtained from <see cref="InfiniHud.CreatePanel"/> or <see cref="InfiniHud.CreatePanelWithBackground"/>.
    /// </summary>
    public sealed class HudPanel
    {
        /// <summary>The panel's name as passed to the factory method.</summary>
        public string Name { get; }

        /// <summary>The underlying Unity GameObject. Null after destruction.</summary>
        public GameObject Root { get; }

        /// <summary>Whether the panel's GameObject is currently active.</summary>
        public bool IsVisible => Root != null && Root.activeSelf;

        /// <summary>Shows or hides the entire panel and all its children.</summary>
        public void SetVisible(bool visible)
        {
            if (Root != null) Root.SetActive(visible);
        }

        /// <summary>Changes the panel's RectTransform size.</summary>
        public void Resize(Vector2 newSize)
        {
            if (Root == null) return;
            var rt = (RectTransform)Root.transform;
            rt.sizeDelta = newSize;
        }

        internal HudPanel(string name, GameObject root)
        {
            Name = name;
            Root = root;
        }
    }

    /// <summary>
    /// A composite HUD element containing a background, label, and value text.
    /// Returned by <see cref="InfiniHud.CreateTile"/>.
    /// </summary>
    public sealed class HudTile
    {
        /// <summary>The tile's background image.</summary>
        public Image? Background { get; }

        /// <summary>The small label text (e.g., "HEALTH").</summary>
        public TextMeshProUGUI? Label { get; }

        /// <summary>The large value text (e.g., "85").</summary>
        public TextMeshProUGUI? Value { get; }

        /// <summary>Updates the value text content.</summary>
        public void SetValue(string text)
        {
            if (Value != null) Value.text = text;
        }

        /// <summary>Updates the label text content.</summary>
        public void SetLabel(string text)
        {
            if (Label != null) Label.text = text;
        }

        /// <summary>Shows or hides all three tile components together.</summary>
        public void SetVisible(bool visible)
        {
            if (Background != null) Background.gameObject.SetActive(visible);
            if (Label != null) Label.gameObject.SetActive(visible);
            if (Value != null) Value.gameObject.SetActive(visible);
        }

        internal HudTile(Image? background, TextMeshProUGUI? label, TextMeshProUGUI? value)
        {
            Background = background;
            Label = label;
            Value = value;
        }
    }
}

/// <summary>Which edge of a panel to place an accent stripe on.</summary>
public enum HudAccentEdge { Left, Right, Top, Bottom }
