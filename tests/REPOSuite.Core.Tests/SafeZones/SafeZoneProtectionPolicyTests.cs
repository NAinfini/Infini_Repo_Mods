using REPOSuite.Core.SafeZones;
using Xunit;

namespace REPOSuite.Core.Tests.SafeZones;

public sealed class SafeZoneProtectionPolicyTests
{
    [Fact]
    public void ShouldBlockPlayerDamageReturnsFalseWhenDisabled()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: false,
            protectTruck: true,
            protectExtraction: true);

        Assert.False(policy.ShouldBlockPlayerDamage(isInTruck: true, isInExtraction: true));
    }

    [Fact]
    public void ShouldBlockPlayerDamageReturnsTrueInProtectedTruck()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: true,
            protectExtraction: false);

        Assert.True(policy.ShouldBlockPlayerDamage(isInTruck: true, isInExtraction: false));
    }

    [Fact]
    public void ShouldBlockPlayerDamageReturnsTrueInProtectedExtractionZone()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: false,
            protectExtraction: true);

        Assert.True(policy.ShouldBlockPlayerDamage(isInTruck: false, isInExtraction: true));
    }

    [Fact]
    public void ShouldBlockPlayerDamageReturnsFalseOutsideProtectedZones()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: true,
            protectExtraction: true);

        Assert.False(policy.ShouldBlockPlayerDamage(isInTruck: false, isInExtraction: false));
    }

    [Fact]
    public void ShouldBlockValuableDamageReturnsTrueForValuableInProtectedTruck()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: true,
            protectExtraction: false);

        Assert.True(policy.ShouldBlockValuableDamage(isValuable: true, isInTruck: true, isInExtraction: false));
    }

    [Fact]
    public void ShouldBlockValuableDamageReturnsTrueForValuableInProtectedExtraction()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: false,
            protectExtraction: true);

        Assert.True(policy.ShouldBlockValuableDamage(isValuable: true, isInTruck: false, isInExtraction: true));
    }

    [Fact]
    public void ShouldBlockValuableDamageReturnsFalseForNonValuableOrUnprotectedZone()
    {
        var policy = new SafeZoneProtectionPolicy(
            isEnabled: true,
            protectTruck: true,
            protectExtraction: false);

        Assert.False(policy.ShouldBlockValuableDamage(isValuable: false, isInTruck: true, isInExtraction: false));
        Assert.False(policy.ShouldBlockValuableDamage(isValuable: true, isInTruck: false, isInExtraction: true));
    }
}
