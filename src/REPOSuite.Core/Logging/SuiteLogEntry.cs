using System;

namespace REPOSuite.Core.Logging;

public sealed class SuiteLogEntry
{
    public SuiteLogEntry(DateTimeOffset timestamp, SuiteLogLevel level, string moduleTag, string message)
    {
        Timestamp = timestamp;
        Level = level;
        ModuleTag = moduleTag;
        Message = message;
    }

    public DateTimeOffset Timestamp { get; }

    public SuiteLogLevel Level { get; }

    public string ModuleTag { get; }

    public string Message { get; }
}
