using System;

namespace REPOSuite.Core.Diagnostics;

public sealed class JoinWatchdog
{
    private readonly float _timeoutSeconds;
    private float? _startedAtSeconds;

    public JoinWatchdog(float timeoutSeconds)
    {
        _timeoutSeconds = Math.Max(0, timeoutSeconds);
    }

    public bool IsActive => _startedAtSeconds.HasValue;

    public void Start(float pressedAtSeconds)
    {
        _startedAtSeconds = Math.Max(0, pressedAtSeconds);
    }

    public void Stop()
    {
        _startedAtSeconds = null;
    }

    public bool IsStuck(float nowSeconds)
    {
        return _startedAtSeconds.HasValue &&
            Math.Max(0, nowSeconds) - _startedAtSeconds.Value > _timeoutSeconds;
    }
}
