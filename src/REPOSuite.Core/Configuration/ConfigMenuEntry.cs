using System;
using System.Globalization;

namespace REPOSuite.Core.Configuration;

public sealed class ConfigMenuEntry
{
    public ConfigMenuEntry(
        string pluginName,
        string section,
        string key,
        Type valueType,
        object? value,
        object? minimum,
        object? maximum,
        bool hidden = false)
    {
        PluginName = string.IsNullOrWhiteSpace(pluginName) ? "Unknown" : pluginName;
        Section = string.IsNullOrWhiteSpace(section) ? "General" : section;
        Key = string.IsNullOrWhiteSpace(key) ? "Setting" : key;
        ValueType = valueType ?? typeof(string);
        Value = value;
        Minimum = minimum;
        Maximum = maximum;
        Hidden = hidden;
    }

    public string PluginName { get; }

    public string Section { get; }

    public string Key { get; }

    public Type ValueType { get; }

    public object? Value { get; }

    public object? Minimum { get; }

    public object? Maximum { get; }

    public bool Hidden { get; }

    public string RangeText =>
        Minimum is null || Maximum is null
            ? string.Empty
            : $"{FormatValue(Minimum)} - {FormatValue(Maximum)}";

    private static string FormatValue(object value)
    {
        return value switch
        {
            IFormattable formattable => formattable.ToString("0.###", CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };
    }
}
