using REPOSuite.Core.Configuration;

namespace REPOSuite.Core.Tests.Configuration;

public sealed class SettingsModsButtonPolicyTests
{
    [Fact]
    public void FindInsertionIndexPlacesModsBeforeBackButton()
    {
        var labels = new[] { "Gameplay", "Graphics", "Audio", "Controls", "Back" };

        Assert.Equal(4, SettingsModsButtonPlacementPolicy.FindInsertionIndex(labels));
    }

    [Fact]
    public void FindInsertionIndexFallsBackToEndWhenBackButtonIsMissing()
    {
        var labels = new[] { "Gameplay", "Graphics", "Audio", "Controls" };

        Assert.Equal(4, SettingsModsButtonPlacementPolicy.FindInsertionIndex(labels));
    }

    [Theory]
    [InlineData("Infini Mods Button", "Mods")]
    [InlineData("Infini Mods Button(Clone)", "Mods")]
    public void IsModsButton_RecognizesInstalledSettingsButton(string objectName, string buttonText)
    {
        Assert.True(SettingsModsButtonPolicy.IsModsButton(objectName, buttonText));
    }

    [Theory]
    [InlineData("Menu Button - Gameplay", "Gameplay")]
    [InlineData("Menu Button - Gameplay", "Mods")]
    [InlineData("Infini Mods Button", "Gameplay")]
    [InlineData("", "Mods")]
    [InlineData("Infini Mods Button", "")]
    public void IsModsButton_RejectsUnrelatedOrIncompleteButtons(string objectName, string buttonText)
    {
        Assert.False(SettingsModsButtonPolicy.IsModsButton(objectName, buttonText));
    }
}
