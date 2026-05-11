using System;
using System.Collections.Generic;
using BepInEx.Logging;

namespace InfiniCore;

/// <summary>
/// Tagged logger that wraps BepInEx <see cref="ManualLogSource"/> and prefixes every message with a tag.
/// Provides semantic log methods for common mod concerns (lifecycle, config, patches, guards).
/// </summary>
public sealed class InfiniLog
{
    private readonly ManualLogSource _source;
    private readonly string _tag;
    private readonly HashSet<string> _onceSeen = new HashSet<string>(StringComparer.Ordinal);

    /// <param name="source">The BepInEx log source to write to.</param>
    /// <param name="tag">Short identifier shown in brackets before each message.</param>
    public InfiniLog(ManualLogSource source, string tag)
    {
        _source = source;
        _tag = tag;
    }

    /// <summary>Logs a debug-level message. Only visible when BepInEx log level includes Debug.</summary>
    public void Debug(string message) => _source.LogDebug($"[{_tag}] {message}");

    /// <summary>Logs an info-level message.</summary>
    public void Info(string message) => _source.LogInfo($"[{_tag}] {message}");

    /// <summary>Logs a warning-level message.</summary>
    public void Warn(string message) => _source.LogWarning($"[{_tag}] {message}");

    /// <summary>Logs an error-level message.</summary>
    public void Error(string message) => _source.LogError($"[{_tag}] {message}");

    /// <summary>Logs an error-level message with full exception details.</summary>
    public void Error(string message, Exception ex) => _source.LogError($"[{_tag}] {message}: {ex}");

    /// <summary>Logs an info message at most once per <paramref name="key"/> for this logger's lifetime.</summary>
    /// <param name="key">Dedup key — same key will not log again.</param>
    /// <param name="message">The message to log.</param>
    public void InfoOnce(string key, string message)
    {
        if (_onceSeen.Add(key))
            _source.LogInfo($"[{_tag}] {message}");
    }

    /// <summary>Logs a debug message at most once per <paramref name="key"/>.</summary>
    public void DebugOnce(string key, string message)
    {
        if (_onceSeen.Add(key))
            _source.LogDebug($"[{_tag}] {message}");
    }

    /// <summary>Logs a warning at most once per <paramref name="key"/>.</summary>
    public void WarnOnce(string key, string message)
    {
        if (_onceSeen.Add(key))
            _source.LogWarning($"[{_tag}] {message}");
    }

    /// <summary>Logs a plugin lifecycle event (loaded, destroyed, scene change).</summary>
    public void Lifecycle(string phase) => _source.LogInfo($"[{_tag}] {phase}");

    /// <summary>Logs a config value at info level. Use in <c>Awake</c> to record effective config.</summary>
    public void Config(string key, object? value) => _source.LogInfo($"[{_tag}] Config {key} = {value}");

    /// <summary>Logs that a Harmony patch was applied to <paramref name="target"/>.</summary>
    public void Patch(string target) => _source.LogDebug($"[{_tag}] Patch applied: {target}");

    /// <summary>Logs a guard clause that caused an early return.</summary>
    public void Guard(string reason) => _source.LogDebug($"[{_tag}] Guard: {reason}");

    /// <summary>
    /// Executes <paramref name="action"/> inside a try-catch, logging any exception at error level.
    /// Use to wrap Harmony patch bodies so one patch failure doesn't crash the game.
    /// </summary>
    /// <param name="log">Logger to report errors to.</param>
    /// <param name="patchName">Human-readable patch identifier for the error message.</param>
    /// <param name="action">The patch logic to execute.</param>
    public static void WrapPatch(InfiniLog log, string patchName, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            log.Error($"Patch {patchName} failed", ex);
        }
    }
}
