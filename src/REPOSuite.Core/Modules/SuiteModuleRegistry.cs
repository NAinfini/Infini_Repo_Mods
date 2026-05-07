using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Modules;

public sealed class SuiteModuleRegistry
{
    private readonly Dictionary<SuiteModuleId, SuiteModuleRegistration> _registrations = new();

    public void Register(SuiteModuleRegistration registration)
    {
        if (registration is null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        var id = registration.Descriptor.Id;
        if (_registrations.ContainsKey(id))
        {
            throw new InvalidOperationException($"Module {id} is already registered.");
        }

        _registrations.Add(id, registration);
    }

    public IReadOnlyList<SuiteModuleRegistration> GetEnabledModules()
    {
        return _registrations.Values
            .Where(registration => registration.IsEnabled)
            .OrderBy(registration => registration.Descriptor.Id)
            .ToArray();
    }

    public IReadOnlyList<SuiteModuleRegistration> GetDisabledModules()
    {
        return _registrations.Values
            .Where(registration => !registration.IsEnabled)
            .OrderBy(registration => registration.Descriptor.Id)
            .ToArray();
    }

    public IReadOnlyList<SuiteModuleRegistration> GetAllModules()
    {
        return _registrations.Values
            .OrderBy(registration => registration.Descriptor.Id)
            .ToArray();
    }
}
