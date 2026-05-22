using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Runtime;

public sealed class RuntimeCallbackFailureTracker
{
    private readonly List<RuntimeCallbackFailure> _failures = new();
    private readonly object _syncRoot = new();
    private readonly int _capacity;

    public RuntimeCallbackFailureTracker(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Runtime callback failure capacity must be greater than zero.");
        }

        _capacity = capacity;
    }

    public void RecordFailure(string phase, string handler, string exceptionType, string message)
    {
        var failure = new RuntimeCallbackFailure(phase, handler, exceptionType, message, count: 1);
        lock (_syncRoot)
        {
            var existingIndex = _failures.FindIndex(entry =>
                string.Equals(entry.Phase, failure.Phase, StringComparison.Ordinal) &&
                string.Equals(entry.Handler, failure.Handler, StringComparison.Ordinal) &&
                string.Equals(entry.ExceptionType, failure.ExceptionType, StringComparison.Ordinal));

            if (existingIndex >= 0)
            {
                var existing = _failures[existingIndex];
                _failures[existingIndex] = new RuntimeCallbackFailure(
                    existing.Phase,
                    existing.Handler,
                    existing.ExceptionType,
                    failure.Message,
                    existing.Count + 1);
                return;
            }

            _failures.Add(failure);
            while (_failures.Count > _capacity)
            {
                _failures.RemoveAt(0);
            }
        }
    }

    public IReadOnlyList<RuntimeCallbackFailure> GetRecentFailures()
    {
        lock (_syncRoot)
        {
            return _failures.ToArray();
        }
    }
}
