namespace REPOSuite.Core.Tests.Runtime;

public sealed class RuntimeHostSourceTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void RuntimeHostIsCreatedAsPersistentRoot()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniCore", "InfiniRuntimeHost.cs"));

        Assert.Contains("DontDestroyOnLoad(host);", source);
        Assert.Contains("host.AddComponent<InfiniRuntimeHost>();", source);
        Assert.DoesNotContain("host.SetActive(false);", source);
    }

    [Fact]
    public void RuntimeHostRecreatesWhenDestroyedOutsideApplicationQuit()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniCore", "InfiniRuntimeHost.cs"));

        Assert.Contains("_applicationQuitting", source);
        Assert.Contains("InfiniRuntimeHost was destroyed; recreating persistent host.", source);
        Assert.Contains("Ensure();", source);
    }
}
