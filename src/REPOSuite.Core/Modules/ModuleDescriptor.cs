using System;

namespace REPOSuite.Core.Modules;

public sealed class ModuleDescriptor
{
    private ModuleDescriptor(SuiteModuleId id, string displayName, string description)
    {
        Id = id;
        DisplayName = displayName;
        Description = description;
    }

    public SuiteModuleId Id { get; }

    public string DisplayName { get; }

    public string Description { get; }

    public static ModuleDescriptor Create(SuiteModuleId id, string displayName, string description)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Module displayName is required.", nameof(displayName));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Module description is required.", nameof(description));
        }

        return new ModuleDescriptor(id, displayName.Trim(), description.Trim());
    }
}
