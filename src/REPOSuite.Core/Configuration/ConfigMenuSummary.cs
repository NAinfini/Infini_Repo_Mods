using System.Globalization;

namespace REPOSuite.Core.Configuration;

public sealed class ConfigMenuSummary
{
    public ConfigMenuSummary(int moduleCount, int settingCount, int enabledModuleCount)
    {
        ModuleCount = moduleCount < 0 ? 0 : moduleCount;
        SettingCount = settingCount < 0 ? 0 : settingCount;
        EnabledModuleCount = enabledModuleCount < 0 ? 0 : enabledModuleCount;
    }

    public int ModuleCount { get; }

    public int SettingCount { get; }

    public int EnabledModuleCount { get; }

    public string EnabledModulesText =>
        string.Concat(
            EnabledModuleCount.ToString(CultureInfo.InvariantCulture),
            " / ",
            ModuleCount.ToString(CultureInfo.InvariantCulture),
            " enabled");
}
