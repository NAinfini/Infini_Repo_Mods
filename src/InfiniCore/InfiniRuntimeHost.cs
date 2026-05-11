using System;
using System.Collections;
using UnityEngine;

namespace InfiniCore;

/// <summary>
/// Persistent <see cref="MonoBehaviour"/> singleton that provides a centralized Update/OnGUI loop
/// and coroutine runner. Survives scene loads via <see cref="UnityEngine.Object.DontDestroyOnLoad"/>.
/// Mods register callbacks instead of creating their own MonoBehaviours.
/// </summary>
public sealed class InfiniRuntimeHost : MonoBehaviour
{
    private static InfiniRuntimeHost? _instance;
    private static bool _creating;
    private static bool _quitting;
    private static InfiniLog? _log;

    /// <summary>Raised every Unity Update frame. Register via <see cref="RegisterUpdate"/>.</summary>
    public static event Action? OnUpdate;

    /// <summary>Raised every Unity OnGUI frame. Register via <see cref="RegisterGui"/>.</summary>
    public static event Action? OnGui;

    private static InfiniLog Log => _log ??= InfiniCorePlugin.CreateLog("RuntimeHost");

    /// <summary>
    /// Ensures the singleton GameObject exists. Safe to call multiple times —
    /// only creates on the first call. Automatically called by register methods.
    /// </summary>
    public static void Ensure()
    {
        if (_instance != null || _creating || _quitting) return;

        _creating = true;
        var go = new GameObject("InfiniRuntimeHost");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<InfiniRuntimeHost>();
        _creating = false;
        Log.Lifecycle("RuntimeHost created");
    }

    /// <summary>
    /// Subscribes a callback to the per-frame Update loop. Idempotent — re-registering
    /// the same delegate is safe (removes then re-adds to avoid duplicates).
    /// </summary>
    /// <param name="callback">Method to invoke each Update frame.</param>
    public static void RegisterUpdate(Action callback)
    {
        if (callback == null) return;
        OnUpdate -= callback;
        OnUpdate += callback;
        Ensure();
        Log.Debug($"RegisterUpdate: {callback.Method.DeclaringType?.Name}.{callback.Method.Name}");
    }

    /// <summary>Unsubscribes a callback from the Update loop.</summary>
    /// <param name="callback">The previously registered callback to remove.</param>
    public static void UnregisterUpdate(Action callback)
    {
        if (callback == null) return;
        OnUpdate -= callback;
        Log.Debug($"UnregisterUpdate: {callback.Method.DeclaringType?.Name}.{callback.Method.Name}");
    }

    /// <summary>
    /// Subscribes a callback to the OnGUI loop. Idempotent.
    /// </summary>
    /// <param name="callback">Method to invoke each OnGUI frame.</param>
    public static void RegisterGui(Action callback)
    {
        if (callback == null) return;
        OnGui -= callback;
        OnGui += callback;
        Ensure();
        Log.Debug($"RegisterGui: {callback.Method.DeclaringType?.Name}.{callback.Method.Name}");
    }

    /// <summary>Unsubscribes a callback from the OnGUI loop.</summary>
    /// <param name="callback">The previously registered callback to remove.</param>
    public static void UnregisterGui(Action callback)
    {
        if (callback == null) return;
        OnGui -= callback;
        Log.Debug($"UnregisterGui: {callback.Method.DeclaringType?.Name}.{callback.Method.Name}");
    }

    /// <summary>
    /// Starts a Unity coroutine on the persistent host object. The coroutine survives scene loads.
    /// </summary>
    /// <param name="routine">The coroutine to run.</param>
    /// <returns>A handle that can be passed to <see cref="Stop"/> to cancel the coroutine, or null if the host is unavailable.</returns>
    public static Coroutine? Run(IEnumerator routine)
    {
        if (routine == null) return null;
        Ensure();
        Log.Debug($"Coroutine started: {routine.GetType().DeclaringType?.Name ?? routine.GetType().Name}");
        return _instance?.StartCoroutine(routine);
    }

    /// <summary>Stops a previously started coroutine.</summary>
    /// <param name="coroutine">The coroutine handle returned by <see cref="Run"/>.</param>
    public static void Stop(Coroutine coroutine)
    {
        if (coroutine == null || _instance == null) return;
        _instance.StopCoroutine(coroutine);
        Log.Debug("Coroutine stopped");
    }

    private void Update()
    {
        var handlers = OnUpdate;
        if (handlers == null) return;

        foreach (Action handler in handlers.GetInvocationList())
        {
            try
            {
                handler();
            }
            catch (Exception ex)
            {
                Log.Error($"Update callback failed [{handler.Method.DeclaringType?.Name}.{handler.Method.Name}]", ex);
            }
        }
    }

    private void OnGUI()
    {
        var handlers = OnGui;
        if (handlers == null) return;

        foreach (Action handler in handlers.GetInvocationList())
        {
            try
            {
                handler();
            }
            catch (Exception ex)
            {
                Log.Error($"OnGUI callback failed [{handler.Method.DeclaringType?.Name}.{handler.Method.Name}]", ex);
            }
        }
    }

    private void OnDestroy()
    {
        Log.Lifecycle("RuntimeHost OnDestroy");
        if (ReferenceEquals(_instance, this)) _instance = null;
        if (!_quitting) Ensure();
    }

    private void OnApplicationQuit()
    {
        Log.Lifecycle("Application quitting");
        _quitting = true;
    }
}
