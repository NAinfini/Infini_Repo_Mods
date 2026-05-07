using System;
using System.Collections.Generic;
using System.Linq;
using REPOSuite.Core.Modules;

namespace REPOSuite.Core.Configuration;

public sealed class SuiteConfigSnapshot
{
    private readonly Dictionary<SuiteModuleId, ModuleConfigSnapshot> _modules;

    private SuiteConfigSnapshot(IEnumerable<ModuleConfigSnapshot> modules)
    {
        _modules = modules.ToDictionary(module => module.ModuleId);
    }

    public IReadOnlyList<ModuleConfigSnapshot> Modules =>
        _modules.Values.OrderBy(module => module.ModuleId).ToArray();

    public static SuiteConfigSnapshot DefaultFor(IEnumerable<ModuleDescriptor> descriptors)
    {
        if (descriptors is null)
        {
            throw new ArgumentNullException(nameof(descriptors));
        }

        return new SuiteConfigSnapshot(descriptors.Select(descriptor =>
            new ModuleConfigSnapshot(descriptor.Id, isEnabled: false)));
    }

    public ModuleConfigSnapshot GetModule(SuiteModuleId moduleId)
    {
        if (!_modules.TryGetValue(moduleId, out var module))
        {
            throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, "Module is not present in this config snapshot.");
        }

        return module;
    }

    public SuiteConfigSnapshot WithModuleEnabled(SuiteModuleId moduleId, bool isEnabled)
    {
        var modules = _modules.Values
            .Select(module => module.ModuleId == moduleId ? module.WithEnabled(isEnabled) : module)
            .ToArray();

        if (modules.All(module => module.ModuleId != moduleId))
        {
            throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, "Module is not present in this config snapshot.");
        }

        return new SuiteConfigSnapshot(modules);
    }

    public IReadOnlyList<SuiteModuleId> GetEnabledModuleIds()
    {
        return _modules.Values
            .Where(module => module.IsEnabled)
            .OrderBy(module => module.ModuleId)
            .Select(module => module.ModuleId)
            .ToArray();
    }
}
