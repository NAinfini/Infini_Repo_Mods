using REPOSuite.Core.Revive;
using Xunit;

namespace REPOSuite.Core.Tests.Revive;

public sealed class ReviveHeadPresentationTests
{
    [Fact]
    public void BuildShowsReadyWhenHeadIsInConfiguredZone()
    {
        var presentation = ReviveHeadPresentation.Build(
            isEnabled: true,
            reviveInTruck: true,
            reviveInExtraction: true,
            isInTruck: true,
            isInExtraction: false,
            hasRevived: false);

        Assert.True(presentation.IsVisible);
        Assert.True(presentation.IsReady);
        Assert.Equal(ReviveHeadPresentationState.Ready, presentation.State);
        Assert.Equal("REVIVE READY", presentation.StateText);
        Assert.Equal("Truck", presentation.ZoneText);
        Assert.Equal("Release the head in the revive zone", presentation.DetailText);
    }

    [Fact]
    public void BuildGuidesCarrierToConfiguredZonesWhenNotReady()
    {
        var presentation = ReviveHeadPresentation.Build(
            isEnabled: true,
            reviveInTruck: false,
            reviveInExtraction: true,
            isInTruck: false,
            isInExtraction: false,
            hasRevived: false);

        Assert.True(presentation.IsVisible);
        Assert.False(presentation.IsReady);
        Assert.Equal(ReviveHeadPresentationState.Waiting, presentation.State);
        Assert.Equal("CARRY TO EXTRACTION", presentation.StateText);
        Assert.Equal("Extraction", presentation.ZoneText);
        Assert.Equal("Configured revive zone is not reached yet", presentation.DetailText);
    }

    [Fact]
    public void BuildMarksRevivedStateAsBrieflyVisible()
    {
        var presentation = ReviveHeadPresentation.Build(
            isEnabled: true,
            reviveInTruck: true,
            reviveInExtraction: true,
            isInTruck: true,
            isInExtraction: true,
            hasRevived: true);

        Assert.True(presentation.IsVisible);
        Assert.False(presentation.IsReady);
        Assert.Equal(ReviveHeadPresentationState.Done, presentation.State);
        Assert.Equal("REVIVED", presentation.StateText);
        Assert.Equal("Truck or Extraction", presentation.ZoneText);
        Assert.Equal("Revive trigger already completed", presentation.DetailText);
    }

    [Fact]
    public void BuildHidesWhenModOrZonesAreDisabled()
    {
        var disabled = ReviveHeadPresentation.Build(
            isEnabled: false,
            reviveInTruck: true,
            reviveInExtraction: true,
            isInTruck: true,
            isInExtraction: true,
            hasRevived: false);

        var noZones = ReviveHeadPresentation.Build(
            isEnabled: true,
            reviveInTruck: false,
            reviveInExtraction: false,
            isInTruck: false,
            isInExtraction: false,
            hasRevived: false);

        Assert.False(disabled.IsVisible);
        Assert.Equal(ReviveHeadPresentationState.Disabled, disabled.State);
        Assert.False(noZones.IsVisible);
        Assert.Equal(ReviveHeadPresentationState.Disabled, noZones.State);
    }

    [Fact]
    public void BuildShowsBlockedWhenHeadIsInCart()
    {
        var presentation = ReviveHeadPresentation.Build(
            isEnabled: true,
            reviveInTruck: true,
            reviveInExtraction: true,
            isInTruck: true,
            isInExtraction: false,
            hasRevived: false,
            isInCart: true);

        Assert.True(presentation.IsVisible);
        Assert.False(presentation.IsReady);
        Assert.Equal(ReviveHeadPresentationState.Blocked, presentation.State);
        Assert.Equal("REVIVE BLOCKED", presentation.StateText);
        Assert.Equal("Remove head from cart", presentation.DetailText);
    }
}
