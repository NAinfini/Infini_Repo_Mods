using REPOSuite.Core.Modules;

namespace REPOSuite.Core.Configuration;

public sealed class ModuleConfigSnapshot
{
    public ModuleConfigSnapshot(SuiteModuleId moduleId, bool isEnabled)
    {
        ModuleId = moduleId;
        IsEnabled = isEnabled;
    }

    public SuiteModuleId ModuleId { get; }

    public bool IsEnabled { get; }

    public ModuleConfigSnapshot WithEnabled(bool isEnabled)
    {
        return new ModuleConfigSnapshot(ModuleId, isEnabled);
    }
}
