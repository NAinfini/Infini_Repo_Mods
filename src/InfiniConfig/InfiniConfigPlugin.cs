using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using InfiniMenuLib;
using REPOSuite.Core.Configuration;
using UnityEngine;

namespace InfiniConfig;

[BepInDependency(InfiniMenuLibPlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniConfigPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.config";
    public const string PluginName = "InfiniConfig";
    public const string PluginVersion = "0.1.0";
    private const string HideTag = "HideFromInfiniConfig";

    private ConfigEntry<KeyboardShortcut>? _toggleKey;
    private ConfigEntry<bool>? _showOnlyInfiniPlugins;
    private IReadOnlyList<ConfigMenuGroup> _groups = Array.Empty<ConfigMenuGroup>();

    private void Awake()
    {
        _toggleKey = Config.Bind("InfiniConfig", "ToggleKey", new KeyboardShortcut(KeyCode.F10), "Open or close the Infini config menu.");
        _showOnlyInfiniPlugins = Config.Bind("InfiniConfig", "ShowOnlyInfiniPlugins", true, "Only show Infini plugin configuration entries.");
        InfiniMenuLibPlugin.SetDrawer("Infini Config", DrawConfigWindow);
        Logger.LogInfo($"{PluginName} loaded.");
    }

    private void Update()
    {
        if (_toggleKey?.Value.IsDown() == true)
        {
            Refresh();
            InfiniMenuLibPlugin.Toggle();
        }
    }

    private void Refresh()
    {
        _groups = ConfigMenuModel.BuildGroups(EnumerateEntries());
    }

    private IEnumerable<ConfigMenuEntry> EnumerateEntries()
    {
        foreach (var plugin in Chainloader.PluginInfos.Values.OrderBy(info => info.Metadata.Name))
        {
            if (_showOnlyInfiniPlugins?.Value == true &&
                !plugin.Metadata.Name.StartsWith("Infini", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (var pair in plugin.Instance.Config)
            {
                var entry = pair.Value;
                if (IsHidden(entry))
                {
                    continue;
                }

                var range = GetRange(entry.Description.AcceptableValues);
                yield return new ConfigMenuEntry(
                    plugin.Metadata.Name,
                    pair.Key.Section,
                    pair.Key.Key,
                    entry.SettingType,
                    entry.BoxedValue,
                    range.Minimum,
                    range.Maximum);
            }
        }
    }

    private void DrawConfigWindow()
    {
        if (_groups.Count == 0)
        {
            Refresh();
        }

        GUILayout.Label($"Toggle: {_toggleKey?.Value}");
        InfiniMenuLibPlugin.BeginScroll();
        foreach (var group in _groups)
        {
            GUILayout.Label(group.PluginName, GUI.skin.box);
            foreach (var section in group.Sections)
            {
                GUILayout.Label(section.Name);
                foreach (var entry in section.Entries)
                {
                    DrawEntry(entry);
                }
            }
        }

        InfiniMenuLibPlugin.EndScroll();
    }

    private static void DrawEntry(ConfigMenuEntry model)
    {
        var configEntry = FindConfigEntry(model);
        if (configEntry is null)
        {
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(model.Key, GUILayout.Width(220f));
        if (model.ValueType == typeof(bool))
        {
            configEntry.BoxedValue = GUILayout.Toggle((bool)configEntry.BoxedValue, string.Empty, GUILayout.Width(48f));
        }
        else if (model.ValueType == typeof(int))
        {
            DrawInt(configEntry, model);
        }
        else if (model.ValueType == typeof(float))
        {
            DrawFloat(configEntry, model);
        }
        else if (model.ValueType == typeof(KeyCode))
        {
            GUILayout.Label(configEntry.BoxedValue.ToString(), GUILayout.Width(180f));
        }
        else if (model.ValueType == typeof(KeyboardShortcut))
        {
            GUILayout.Label(configEntry.BoxedValue.ToString(), GUILayout.Width(240f));
        }
        else
        {
            GUILayout.Label(configEntry.BoxedValue?.ToString() ?? string.Empty);
        }

        GUILayout.EndHorizontal();
    }

    private static void DrawInt(ConfigEntryBase entry, ConfigMenuEntry model)
    {
        var value = Convert.ToSingle(entry.BoxedValue, CultureInfo.InvariantCulture);
        var min = model.Minimum is null ? 0f : Convert.ToSingle(model.Minimum, CultureInfo.InvariantCulture);
        var max = model.Maximum is null ? Math.Max(min + 1f, value + 10f) : Convert.ToSingle(model.Maximum, CultureInfo.InvariantCulture);
        var updated = Mathf.RoundToInt(GUILayout.HorizontalSlider(value, min, max, GUILayout.Width(180f)));
        GUILayout.Label(updated.ToString(CultureInfo.InvariantCulture), GUILayout.Width(60f));
        if (updated != (int)entry.BoxedValue)
        {
            entry.BoxedValue = updated;
        }
    }

    private static void DrawFloat(ConfigEntryBase entry, ConfigMenuEntry model)
    {
        var value = Convert.ToSingle(entry.BoxedValue, CultureInfo.InvariantCulture);
        var min = model.Minimum is null ? 0f : Convert.ToSingle(model.Minimum, CultureInfo.InvariantCulture);
        var max = model.Maximum is null ? Math.Max(min + 1f, value + 10f) : Convert.ToSingle(model.Maximum, CultureInfo.InvariantCulture);
        var updated = GUILayout.HorizontalSlider(value, min, max, GUILayout.Width(180f));
        GUILayout.Label(updated.ToString("0.###", CultureInfo.InvariantCulture), GUILayout.Width(70f));
        if (Math.Abs(updated - value) > 0.001f)
        {
            entry.BoxedValue = updated;
        }
    }

    private static ConfigEntryBase? FindConfigEntry(ConfigMenuEntry model)
    {
        foreach (var plugin in Chainloader.PluginInfos.Values)
        {
            if (!string.Equals(plugin.Metadata.Name, model.PluginName, StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var pair in plugin.Instance.Config)
            {
                if (pair.Key.Section == model.Section && pair.Key.Key == model.Key)
                {
                    return pair.Value;
                }
            }
        }

        return null;
    }

    private static bool IsHidden(ConfigEntryBase entry)
    {
        return entry.Description.Tags.Any(tag => string.Equals(tag?.ToString(), HideTag, StringComparison.Ordinal));
    }

    private static (object? Minimum, object? Maximum) GetRange(AcceptableValueBase? acceptableValues)
    {
        if (acceptableValues is null)
        {
            return (null, null);
        }

        var type = acceptableValues.GetType();
        return (
            type.GetProperty("MinValue")?.GetValue(acceptableValues),
            type.GetProperty("MaxValue")?.GetValue(acceptableValues));
    }
}
