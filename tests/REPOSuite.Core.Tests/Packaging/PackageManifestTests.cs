using System.Text.Json;

namespace REPOSuite.Core.Tests.Packaging;

public sealed class PackageManifestTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void InfiniCoreDoesNotDependOnInfiniConfig()
    {
        var dependencies = ReadDependencies("InfiniCore");

        Assert.DoesNotContain("nainfini-InfiniConfig-0.1.0", dependencies);
    }

    [Fact]
    public void InfiniConfigUsesFirstPartyMenuPackages()
    {
        var dependencies = ReadDependencies("InfiniConfig");

        Assert.Contains("nainf-InfiniMenuLib-0.1.0", dependencies);
        Assert.DoesNotContain("nickklmao-MenuLib-2.5.2", dependencies);
        Assert.DoesNotContain("nickklmao-REPOConfig-1.2.5", dependencies);
    }

    [Fact]
    public void GameplayPackagesDependOnCoreAndConfig()
    {
        foreach (var packageName in Directory.EnumerateDirectories(Path.Combine(RepositoryRoot, "packaging"))
            .Select(Path.GetFileName)
            .Where(name => name is not null && name.StartsWith("Infini", StringComparison.Ordinal))
            .Cast<string>()
            .Except(["InfiniConfig", "InfiniCore", "InfiniMenuLib"]))
        {
            var dependencies = ReadDependencies(packageName);

            Assert.Contains("nainf-InfiniCore-0.1.0", dependencies);
            Assert.Contains("nainf-InfiniConfig-0.1.0", dependencies);
        }
    }

    private static string[] ReadDependencies(string packageName)
    {
        var manifestPath = Path.Combine(RepositoryRoot, "packaging", packageName, "manifest.json");
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));

        return document.RootElement.GetProperty("dependencies")
            .EnumerateArray()
            .Select(element => element.GetString() ?? string.Empty)
            .ToArray();
    }
}
