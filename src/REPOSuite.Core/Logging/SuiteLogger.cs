using System;
using System.Collections.Generic;

namespace REPOSuite.Core.Logging;

public sealed class SuiteLogger
{
    private readonly List<SuiteLogEntry> _entries = new();
    private readonly object _syncRoot = new();
    private readonly int _capacity;

    public SuiteLogger(SuiteLogLevel minimumLevel, int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Logger capacity must be greater than zero.");
        }

        MinimumLevel = minimumLevel;
        _capacity = capacity;
    }

    public SuiteLogLevel MinimumLevel { get; }

    public event Action<SuiteLogEntry>? EntryLogged;

    public void Trace(string moduleName, string message) => Log(SuiteLogLevel.Trace, moduleName, message);

    public void Debug(string moduleName, string message) => Log(SuiteLogLevel.Debug, moduleName, message);

    public void Info(string moduleName, string message) => Log(SuiteLogLevel.Info, moduleName, message);

    public void Warning(string moduleName, string message) => Log(SuiteLogLevel.Warning, moduleName, message);

    public void Error(string moduleName, string message) => Log(SuiteLogLevel.Error, moduleName, message);

    public void Log(SuiteLogLevel level, string moduleName, string message)
    {
        if (string.IsNullOrWhiteSpace(moduleName))
        {
            throw new ArgumentException("Logger moduleName is required.", nameof(moduleName));
        }

        if (level < MinimumLevel)
        {
            return;
        }

        var entry = new SuiteLogEntry(
            DateTimeOffset.UtcNow,
            level,
            $"[{moduleName.Trim()}]",
            message ?? string.Empty);

        lock (_syncRoot)
        {
            _entries.Add(entry);

            while (_entries.Count > _capacity)
            {
                _entries.RemoveAt(0);
            }
        }

        EntryLogged?.Invoke(entry);
    }

    public IReadOnlyList<SuiteLogEntry> GetRecentEntries()
    {
        lock (_syncRoot)
        {
            return _entries.ToArray();
        }
    }
}
