using System;
using HarmonyLib;

namespace InfiniCore;

/// <summary>
/// Safe wrappers around Harmony <see cref="AccessTools"/> reflection helpers.
/// Returns <c>null</c> instead of throwing when a field doesn't exist or the game version changed.
/// </summary>
public static class SafeAccessTools
{
    private static InfiniLog? _log;
    private static InfiniLog Log => _log ??= InfiniCorePlugin.CreateLog("SafeAccess");

    /// <summary>
    /// Creates a Harmony <see cref="AccessTools.FieldRef{T,F}"/> for fast repeated field access.
    /// Returns <c>null</c> if the field doesn't exist or reflection fails.
    /// </summary>
    /// <typeparam name="T">The declaring type that owns the field.</typeparam>
    /// <typeparam name="F">The field's type.</typeparam>
    /// <param name="fieldName">Exact name of the private/internal field.</param>
    /// <returns>A delegate for reading/writing the field, or <c>null</c> on failure.</returns>
    public static AccessTools.FieldRef<T, F>? SafeFieldRef<T, F>(string fieldName)
    {
        try
        {
            var field = AccessTools.Field(typeof(T), fieldName);
            if (field == null)
            {
                Log.Warn($"Field not found: {typeof(T).Name}.{fieldName}");
                return null;
            }
            Log.Debug($"FieldRef created: {typeof(T).Name}.{fieldName}");
            return AccessTools.FieldRefAccess<T, F>(fieldName);
        }
        catch (Exception ex)
        {
            Log.Error($"SafeFieldRef failed for {typeof(T).Name}.{fieldName}", ex);
            return null;
        }
    }

    /// <summary>
    /// Reads a field value via reflection, returning <c>null</c> on failure.
    /// Slower than <see cref="SafeFieldRef{T,F}"/> — use for one-off reads only.
    /// </summary>
    /// <typeparam name="T">The declaring type.</typeparam>
    /// <typeparam name="F">The field type (must be a reference type).</typeparam>
    /// <param name="instance">The object to read from.</param>
    /// <param name="fieldName">Exact field name.</param>
    /// <returns>The field value cast to <typeparamref name="F"/>, or <c>null</c> on failure.</returns>
    public static F? GetFieldSafe<T, F>(T instance, string fieldName) where F : class
    {
        try
        {
            var field = AccessTools.Field(typeof(T), fieldName);
            if (field == null)
            {
                Log.Warn($"Field not found: {typeof(T).Name}.{fieldName}");
                return null;
            }
            return field.GetValue(instance) as F;
        }
        catch (Exception ex)
        {
            Log.Error($"GetFieldSafe failed for {typeof(T).Name}.{fieldName}", ex);
            return null;
        }
    }

    /// <summary>
    /// Reads a field value as <see cref="object"/> via reflection.
    /// Works with both value and reference types. Returns <c>null</c> on failure.
    /// </summary>
    /// <param name="instance">The object to read from.</param>
    /// <param name="fieldName">Exact field name.</param>
    /// <returns>The boxed field value, or <c>null</c> on failure.</returns>
    public static object? GetFieldValue(object instance, string fieldName)
    {
        try
        {
            var field = AccessTools.Field(instance.GetType(), fieldName);
            if (field == null)
            {
                Log.Warn($"Field not found: {instance.GetType().Name}.{fieldName}");
                return null;
            }
            return field.GetValue(instance);
        }
        catch (Exception ex)
        {
            Log.Error($"GetFieldValue failed for {instance.GetType().Name}.{fieldName}", ex);
            return null;
        }
    }
}
