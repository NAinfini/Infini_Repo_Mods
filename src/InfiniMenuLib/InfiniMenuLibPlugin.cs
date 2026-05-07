using System;
using BepInEx;
using UnityEngine;

namespace InfiniMenuLib;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniMenuLibPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.menulib";
    public const string PluginName = "InfiniMenuLib";
    public const string PluginVersion = "0.1.0";

    private static InfiniMenuLibPlugin? _instance;
    private static Action? _drawer;
    private static string _title = "Infini";
    private static Rect _windowRect = new(120f, 80f, 720f, 560f);
    private static Vector2 _scroll;
    private static bool _visible;

    private void Awake()
    {
        _instance = this;
        Logger.LogInfo($"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void OnGUI()
    {
        if (!_visible || _drawer is null)
        {
            return;
        }

        _windowRect = GUI.ModalWindow(GetHashCode(), _windowRect, DrawWindow, _title);
    }

    public static void SetDrawer(string title, Action drawer)
    {
        _title = string.IsNullOrWhiteSpace(title) ? "Infini" : title;
        _drawer = drawer ?? throw new ArgumentNullException(nameof(drawer));
    }

    public static void Toggle()
    {
        _visible = !_visible;
        if (_visible)
        {
            ClampToScreen();
        }
    }

    public static void Show()
    {
        _visible = true;
        ClampToScreen();
    }

    public static void Hide()
    {
        _visible = false;
    }

    public static Vector2 BeginScroll()
    {
        _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));
        return _scroll;
    }

    public static void EndScroll()
    {
        GUILayout.EndScrollView();
    }

    private static void DrawWindow(int windowId)
    {
        GUILayout.BeginVertical();
        _drawer?.Invoke();
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Close", GUILayout.Width(120f), GUILayout.Height(30f)))
        {
            Hide();
        }

        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
        GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
    }

    private static void ClampToScreen()
    {
        var width = Mathf.Clamp(_windowRect.width, 420f, Mathf.Max(420f, Screen.width - 40f));
        var height = Mathf.Clamp(_windowRect.height, 320f, Mathf.Max(320f, Screen.height - 40f));
        _windowRect = new Rect(
            Mathf.Clamp(_windowRect.x, 20f, Mathf.Max(20f, Screen.width - width - 20f)),
            Mathf.Clamp(_windowRect.y, 20f, Mathf.Max(20f, Screen.height - height - 20f)),
            width,
            height);
    }
}
