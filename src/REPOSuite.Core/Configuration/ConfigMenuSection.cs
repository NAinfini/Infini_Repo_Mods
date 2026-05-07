using System.Collections.Generic;

namespace REPOSuite.Core.Configuration;

public sealed class ConfigMenuSection
{
    public ConfigMenuSection(string name, IReadOnlyList<ConfigMenuEntry> entries)
    {
        Name = name;
        Entries = entries;
    }

    public string Name { get; }

    public IReadOnlyList<ConfigMenuEntry> Entries { get; }
}
