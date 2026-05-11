namespace REPOSuite.Core.Tests.Packaging;

public sealed class InfiniFirstPartyMenuTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void InfiniConfigDoesNotUseExternalConfigMenuOrHotkeyFallback()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniConfig", "InfiniConfigPlugin.cs"));

        Assert.Contains("InfiniMenuLibPlugin.PluginGuid", source);
        Assert.DoesNotContain("nickklmao.repoconfig", source);
        Assert.DoesNotContain("ToggleKey", source);
        Assert.DoesNotContain("KeyCode.F10", source);
    }

    [Fact]
    public void PackageScriptBuildsInfiniMenuLib()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot, "scripts", "package-infini.ps1"));

        Assert.Contains("Copy-PackageFiles -PackageName \"InfiniMenuLib\"", source);
        Assert.DoesNotContain("$_.Name -eq \"InfiniMenuLib\"", source);
    }

    [Fact]
    public void InfiniConfigMenuUsesRepoMenuStyleInsteadOfImguiWindows()
    {
        var menuSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniMenuLib", "InfiniMenuLibPlugin.cs"));
        var configSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniConfig", "InfiniConfigPlugin.cs"));
        var combinedSource = menuSource + Environment.NewLine + configSource;

        Assert.DoesNotContain("GUI.ModalWindow", combinedSource);
        Assert.DoesNotContain("GUILayout", combinedSource);
        Assert.DoesNotContain("RegisterGui", combinedSource);
        Assert.Contains("CreatePopupPage", combinedSource);
    }

    [Fact]
    public void InfiniConfigKeepsSettingsBridgeAliveAfterBepInExManagerDestroy()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniConfig", "InfiniConfigPlugin.cs"));

        Assert.DoesNotContain("Instance = null", source);
        Assert.DoesNotContain("InfiniConfigBridge.Show = null", source);
        Assert.Contains("keeping Harmony patches, config instance, and config page bridge active", source);
    }

    [Fact]
    public void InfiniConfigRetriesSettingsButtonInstallWhenSettingsPageUpdates()
    {
        var patchSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniConfig", "MenuPageSettingsStartPatch.cs"));
        var menuSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniMenuLib", "InfiniMenuLibPlugin.cs"));

        Assert.Contains("[HarmonyPatch(typeof(MenuPageSettings), \"Update\")]", patchSource);
        Assert.Contains("InstallSettingsModsButton(__instance)", patchSource);
        Assert.Contains("public static bool InstallSettingsModsButton", menuSource);
    }

    [Fact]
    public void InfiniConfigInstallsModsEntryOnReferenceMenuPages()
    {
        var patchSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniConfig", "MenuPageSettingsStartPatch.cs"));
        var menuSource = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "InfiniMenuLib", "InfiniMenuLibPlugin.cs"));

        Assert.Contains("[HarmonyPatch(typeof(MenuPageMain), \"Start\")]", patchSource);
        Assert.Contains("[HarmonyPatch(typeof(MenuPageLobby), \"Start\")]", patchSource);
        Assert.Contains("[HarmonyPatch(typeof(MenuPageEsc), \"Start\")]", patchSource);
        Assert.Contains("InstallMenuModsButton(__instance.transform)", patchSource);
        Assert.Contains("public static bool InstallMenuModsButton", menuSource);
    }
}
