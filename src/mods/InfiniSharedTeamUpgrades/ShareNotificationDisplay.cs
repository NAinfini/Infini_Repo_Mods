using System.Collections;
using InfiniCore;
using TMPro;
using UnityEngine;

namespace InfiniSharedTeamUpgrades;

internal static class ShareNotificationDisplay
{
    private static InfiniHud.HudPanel? _panel;
    private static TextMeshProUGUI? _text;
    private static Coroutine? _fadeCoroutine;

    private const float DisplayDuration = 3f;
    private const float FadeDuration = 0.5f;

    internal static void Show(string upgradeSuffix, int levels)
    {
        if (!InfiniSharedTeamUpgradesPlugin.ShowShareNotification) return;

        EnsurePanel();
        if (_text == null || _panel == null) return;

        var levelStr = levels > 1 ? $" x{levels}" : "";
        _text.text = $"+{upgradeSuffix}{levelStr}";
        _text.color = new Color(0.4f, 1f, 0.6f, 1f);
        _panel.SetVisible(true);

        if (_fadeCoroutine != null)
            InfiniRuntimeHost.Stop(_fadeCoroutine);
        _fadeCoroutine = InfiniRuntimeHost.Run(FadeCoroutine());
    }

    private static void EnsurePanel()
    {
        if (_panel != null && _panel.Root != null) return;

        _panel = InfiniHud.CreatePanelWithBackground(
            "SharedUpgradeNotify",
            HudAnchor.TopCenter,
            new Vector2(260, 36),
            new Vector2(0, -80),
            new Color(0.06f, 0.07f, 0.08f, 0.85f),
            new Color(0.4f, 1f, 0.6f, 1f),
            HudAccentEdge.Bottom,
            2f);

        if (_panel == null) return;

        _text = InfiniHud.CreateText(
            _panel,
            "Text",
            "",
            16,
            new Color(0.4f, 1f, 0.6f, 1f),
            TextAlignmentOptions.Center,
            new Vector2(240, 30),
            Vector2.zero);

        _panel.SetVisible(false);
    }

    private static IEnumerator FadeCoroutine()
    {
        yield return new WaitForSeconds(DisplayDuration);

        if (_text == null || _panel == null) yield break;

        var elapsed = 0f;
        var startColor = _text.color;
        while (elapsed < FadeDuration)
        {
            elapsed += Time.deltaTime;
            var alpha = Mathf.Lerp(1f, 0f, elapsed / FadeDuration);
            _text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        _panel.SetVisible(false);
        _fadeCoroutine = null;
    }
}
