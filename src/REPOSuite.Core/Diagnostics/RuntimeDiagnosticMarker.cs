using System;

namespace REPOSuite.Core.Diagnostics;

public static class RuntimeDiagnosticMarker
{
    public static string Build(string moduleName, string version, string phase, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(moduleName))
        {
            throw new ArgumentException("Module name is required.", nameof(moduleName));
        }

        if (string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("Version is required.", nameof(version));
        }

        if (string.IsNullOrWhiteSpace(phase))
        {
            throw new ArgumentException("Phase is required.", nameof(phase));
        }

        return string.Concat(
            "InfiniDiagnostics marker module=", moduleName.Trim(),
            " version=", version.Trim(),
            " phase=", phase.Trim(),
            " utc=", utcNow.ToUniversalTime().ToString("O"));
    }
}
