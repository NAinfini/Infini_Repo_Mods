namespace REPOSuite.Core.Diagnostics;

public sealed class InstalledPluginInfo
{
    public InstalledPluginInfo(string guid, string name, string version)
    {
        Guid = Normalize(guid);
        Name = Normalize(name);
        Version = Normalize(version);
    }

    public string Guid { get; }

    public string Name { get; }

    public string Version { get; }

    private static string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim();
    }
}
