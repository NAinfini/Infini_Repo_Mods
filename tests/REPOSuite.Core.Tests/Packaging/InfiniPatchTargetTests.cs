namespace REPOSuite.Core.Tests.Packaging;

public sealed class InfiniPatchTargetTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void SharedHealthPacksUsesHealthPackDestroyLifecycle()
    {
        var source = ReadModSource("InfiniSharedHealthPacks");

        Assert.Contains("[HarmonyPatch(typeof(ItemHealthPack), \"OnDestroy\")]", source);
        Assert.DoesNotContain("[HarmonyPatch(typeof(ItemHealthPack), \"UsedRPC\")]", source);
    }

    [Fact]
    public void FlashlightQolUsesLightOnLifecycle()
    {
        var source = ReadModSource("InfiniFlashlightQol");

        Assert.Contains("[HarmonyPatch(typeof(FlashlightController), \"LightOn\")]", source);
        Assert.DoesNotContain("[HarmonyPatch(typeof(FlashlightController), \"Update\")]", source);
    }

    [Fact]
    public void ShrinkCartUsesObjectLifecycleHooks()
    {
        var source = ReadModSource("InfiniShrinkCart");

        Assert.Contains("[HarmonyPatch(typeof(PhysGrabObject), \"Start\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(PhysGrabObject), \"Update\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(PhysGrabObject), \"GrabStarted\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(PhysGrabCart), \"Start\")]", source);
        Assert.DoesNotContain("[HarmonyPatch(typeof(PhysGrabCart), \"Update\")]", source);
    }

    [Fact]
    public void ExtractionControlUsesReferenceLifecycleHooks()
    {
        var source = ReadModSource("InfiniExtractionControl");

        Assert.Contains("[HarmonyPatch(typeof(ExtractionPoint), \"Start\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(ExtractionPoint), \"Update\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(ExtractionPoint), \"StateSetRPC\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(RunManager), \"UpdateLevel\")]", source);
    }

    [Fact]
    public void SharedTeamUpgradesUsesStatsAndPunManagerHooks()
    {
        var source = ReadModSource("InfiniSharedTeamUpgrades");

        Assert.Contains("[HarmonyPatch(typeof(ItemUpgrade), \"PlayerUpgrade\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(StatsManager), \"Start\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(PunManager), \"UpdateStatRPC\")]", source);
    }

    [Fact]
    public void EndScreenSummaryUsesNetworkedValueLifecycleHooks()
    {
        var source = ReadModSource("InfiniEndScreenSummary");

        Assert.Contains("[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), \"BreakRPC\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(PhysGrabObject), \"DestroyPhysGrabObjectRPC\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(ValuableObject), \"Start\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(ValuableObject), \"DollarValueSetLogic\")]", source);
        Assert.Contains("[HarmonyPatch(typeof(ValuableObject), \"DollarValueSetRPC\")]", source);
        Assert.DoesNotContain("[HarmonyPatch(typeof(ValuableObject), \"AddToDollarHaulList\")]", source);
        Assert.DoesNotContain("[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), \"Break\")]", source);
    }

    [Fact]
    public void MorePlayersDoesNotPatchNetworkRoomFlowByDefault()
    {
        var source = ReadModSource("InfiniMorePlayers");

        Assert.Contains("PatchNetworkRoomFlow\", false", source);
        Assert.Contains("Network room-flow patches are disabled", source);
        Assert.Contains("MorePlayersPolicy.ShouldPatchNetworkRoomFlow", source);
    }

    private static string ReadModSource(string moduleName)
    {
        var modulePath = Path.Combine(RepositoryRoot, "src", "mods", moduleName);
        return string.Join(
            Environment.NewLine,
            Directory.EnumerateFiles(modulePath, "*.cs", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(File.ReadAllText));
    }
}
