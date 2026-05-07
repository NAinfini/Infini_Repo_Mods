using System;

namespace REPOSuite.Core.Modules;

public sealed class SuiteModuleRegistration
{
    private SuiteModuleRegistration(ModuleDescriptor descriptor, bool isEnabled, string? disableReason)
    {
        Descriptor = descriptor;
        IsEnabled = isEnabled;
        DisableReason = disableReason;
    }

    public ModuleDescriptor Descriptor { get; }

    public bool IsEnabled { get; }

    public string? DisableReason { get; }

    public static SuiteModuleRegistration Enabled(ModuleDescriptor descriptor)
    {
        return new SuiteModuleRegistration(
            descriptor ?? throw new ArgumentNullException(nameof(descriptor)),
            isEnabled: true,
            disableReason: null);
    }

    public static SuiteModuleRegistration Disabled(ModuleDescriptor descriptor, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Disabled modules require a reason.", nameof(reason));
        }

        return new SuiteModuleRegistration(
            descriptor ?? throw new ArgumentNullException(nameof(descriptor)),
            isEnabled: false,
            disableReason: reason.Trim());
    }
}
