using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace InfiniShrinkCart;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniShrinkCartPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.shrinkcart";
    public const string PluginName = "InfiniShrinkCart";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _cartGuard;
    private static ConfigEntry<float>? _scaleTiny;
    private static ConfigEntry<float>? _scaleSmall;
    private static ConfigEntry<float>? _scaleMedium;
    private static ConfigEntry<float>? _scaleBig;
    private static ConfigEntry<float>? _scaleWide;
    private static ConfigEntry<float>? _scaleTall;
    private static ConfigEntry<float>? _scaleVeryTall;
    private static ConfigEntry<float>? _scaleValuableBox;
    private static ConfigEntry<float>? _scaleFallback;
    private static ConfigEntry<float>? _scaleSpeedPerSecond;
    private static ConfigEntry<float>? _cartMassMultiplier;
    private static ConfigEntry<bool>? _enemyInstakill;
    private static ConfigEntry<float>? _enemyKillRadius;

    private static readonly Dictionary<PhysGrabObject, CartObjectState> ObjectStates = new();
    private static readonly HashSet<PhysGrabCart> KnownCarts = new();
    private static readonly Dictionary<EnemyHealth, float> EnemyKillTimes = new();
    private static float _lastEnemyKillCleanup;
    private static float _lastObjectStateCleanup;

    private static readonly AccessTools.FieldRef<PhysGrabCart, List<PhysGrabObject>>? ItemsInCartRef =
        SafeAccessTools.SafeFieldRef<PhysGrabCart, List<PhysGrabObject>>("itemsInCart");

    private static readonly AccessTools.FieldRef<PhysGrabObject, bool>? IsValuableRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObject, bool>("isValuable");

    private static readonly AccessTools.FieldRef<PhysGrabObject, bool>? IsEnemyRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObject, bool>("isEnemy");

    private static readonly AccessTools.FieldRef<PhysGrabObject, Rigidbody>? RbRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObject, Rigidbody>("rb");

    private static readonly AccessTools.FieldRef<PhysGrabObject, EnemyRigidbody>? EnemyRigidbodyRef =
        SafeAccessTools.SafeFieldRef<PhysGrabObject, EnemyRigidbody>("enemyRigidbody");

    private static readonly AccessTools.FieldRef<Enemy, EnemyHealth>? EnemyHealthRef =
        SafeAccessTools.SafeFieldRef<Enemy, EnemyHealth>("Health");

    private static readonly AccessTools.FieldRef<EnemyHealth, bool>? EnemyDeadRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, bool>("dead");

    private static readonly AccessTools.FieldRef<EnemyHealth, int>? EnemyHealthCurrentRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, int>("healthCurrent");

    private static readonly MethodInfo? EnemyHurtMethod =
        AccessTools.Method(typeof(EnemyHealth), "Hurt");

    private static readonly MethodInfo? EnemyDeathMethod =
        AccessTools.Method(typeof(EnemyHealth), "Death", new[] { typeof(Vector3) });

    private static readonly AccessTools.FieldRef<ValuableObject, PhysGrabObjectImpactDetector>? ValuableImpactRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, PhysGrabObjectImpactDetector>("impactDetector");

    private static readonly AccessTools.FieldRef<ValuableObject, float>? DollarValueCurrentRef =
        SafeAccessTools.SafeFieldRef<ValuableObject, float>("dollarValueCurrent");

    internal static InfiniLog Log { get; private set; } = null!;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);
        _enabled = Config.Bind("InfiniShrinkCart", "Enabled", true, "Enable verified Shrink Cart behavior.");
        _cartGuard = Config.Bind("InfiniShrinkCart", "CartGuard", true, "Prevent valuable value loss while inside a C.A.R.T.");
        _scaleTiny = Config.Bind("InfiniShrinkCart", "ScaleTiny", 0.90f, new ConfigDescription("Scale multiplier for Tiny valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleSmall = Config.Bind("InfiniShrinkCart", "ScaleSmall", 0.80f, new ConfigDescription("Scale multiplier for Small valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleMedium = Config.Bind("InfiniShrinkCart", "ScaleMedium", 0.55f, new ConfigDescription("Scale multiplier for Medium valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleBig = Config.Bind("InfiniShrinkCart", "ScaleBig", 0.20f, new ConfigDescription("Scale multiplier for Big valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleWide = Config.Bind("InfiniShrinkCart", "ScaleWide", 0.25f, new ConfigDescription("Scale multiplier for Wide valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleTall = Config.Bind("InfiniShrinkCart", "ScaleTall", 0.20f, new ConfigDescription("Scale multiplier for Tall valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleVeryTall = Config.Bind("InfiniShrinkCart", "ScaleVeryTall", 0.15f, new ConfigDescription("Scale multiplier for Very Tall valuables.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleValuableBox = Config.Bind("InfiniShrinkCart", "ScaleValuableBox", 0.40f, new ConfigDescription("Scale multiplier for cosmetic/token boxes. Set to 1 to disable shrinking.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleFallback = Config.Bind("InfiniShrinkCart", "ScaleFallback", 0.60f, new ConfigDescription("Scale multiplier for uncategorized items.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleSpeedPerSecond = Config.Bind("InfiniShrinkCart", "ScaleSpeedPerSecond", 0.45f, new ConfigDescription("How quickly objects shrink or restore.", new AcceptableValueRange<float>(0.1f, 20f)));
        _cartMassMultiplier = Config.Bind("InfiniShrinkCart", "CartMassMultiplier", 1f, new ConfigDescription("Mass multiplier for all items while in C.A.R.T. (< 1 = lighter cart, easier to push).", new AcceptableValueRange<float>(0.1f, 3f)));
        _enemyInstakill = Config.Bind("InfiniShrinkCart", "EnemyInstakill", true, "Kill enemies placed inside C.A.R.T.");
        _enemyKillRadius = Config.Bind("InfiniShrinkCart", "EnemyKillRadius", 0.1f,
            new ConfigDescription("Radius around C.A.R.T. that kills enemies. 0 = only game's built-in 'in cart' detection.", new AcceptableValueRange<float>(0f, 15f)));
        Log.Config("Enabled", _enabled.Value);
        Log.Config("CartGuard", _cartGuard.Value);
        Log.Config("ScaleTiny", _scaleTiny.Value);
        Log.Config("ScaleSmall", _scaleSmall.Value);
        Log.Config("ScaleMedium", _scaleMedium.Value);
        Log.Config("ScaleBig", _scaleBig.Value);
        Log.Config("ScaleWide", _scaleWide.Value);
        Log.Config("ScaleTall", _scaleTall.Value);
        Log.Config("ScaleVeryTall", _scaleVeryTall.Value);
        Log.Config("ScaleValuableBox", _scaleValuableBox.Value);
        Log.Config("ScaleFallback", _scaleFallback.Value);
        Log.Config("ScaleSpeedPerSecond", _scaleSpeedPerSecond.Value);
        Log.Config("CartMassMultiplier", _cartMassMultiplier.Value);
        Log.Config("EnemyInstakill", _enemyInstakill.Value);
        Log.Config("EnemyKillRadius", _enemyKillRadius.Value);
        new Harmony(PluginGuid).PatchAll(typeof(InfiniShrinkCartPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    // --- Inline ShrinkCartPolicy helpers ---

    private static float ClampPositive(float value, float fallback)
    {
        return value > 0 && !float.IsNaN(value) && !float.IsInfinity(value) ? value : fallback;
    }

    private static float MoveTowards(float current, float target, float maxDelta)
    {
        if (Math.Abs(target - current) <= maxDelta) return target;
        return current + Math.Sign(target - current) * maxDelta;
    }

    private static bool ShouldExcludeFromScaling(bool isEnemy, string? itemName)
    {
        if (isEnemy) return true;
        if (string.IsNullOrWhiteSpace(itemName)) return false;
        return itemName!.IndexOf("C.A.R.T. Cannon", StringComparison.OrdinalIgnoreCase) >= 0 ||
               itemName.IndexOf("C.A.R.T. Laser", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool IsValuableBox(PhysGrabObject physGrabObject)
    {
        if (physGrabObject == null) return false;
        if (physGrabObject.GetComponent<CosmeticWorldObject>() != null
            || physGrabObject.GetComponentInParent<CosmeticWorldObject>() != null
            || physGrabObject.GetComponentInChildren<CosmeticWorldObject>(true) != null)
            return true;
        if (physGrabObject.GetComponent<ItemValuableBox>() != null
            || physGrabObject.GetComponentInParent<ItemValuableBox>() != null
            || physGrabObject.GetComponentInChildren<ItemValuableBox>(true) != null)
            return true;
        return false;
    }

    private static float GetScaleForCategory(PhysGrabObject physGrabObject)
    {
        if (IsValuableBox(physGrabObject))
            return _scaleValuableBox?.Value ?? 0.40f;

        var itemName = CleanPrefabName(physGrabObject.name);

        try
        {
            if (RunManager.instance?.levelCurrent?.ValuablePresets != null)
            {
                foreach (var preset in RunManager.instance.levelCurrent.ValuablePresets)
                {
                    if (preset == null) continue;
                    if (ContainsItem(preset.tiny, itemName)) return _scaleTiny?.Value ?? 0.90f;
                    if (ContainsItem(preset.small, itemName)) return _scaleSmall?.Value ?? 0.80f;
                    if (ContainsItem(preset.medium, itemName)) return _scaleMedium?.Value ?? 0.55f;
                    if (ContainsItem(preset.big, itemName)) return _scaleBig?.Value ?? 0.40f;
                    if (ContainsItem(preset.wide, itemName)) return _scaleWide?.Value ?? 0.45f;
                    if (ContainsItem(preset.tall, itemName)) return _scaleTall?.Value ?? 0.40f;
                    if (ContainsItem(preset.veryTall, itemName)) return _scaleVeryTall?.Value ?? 0.35f;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to resolve valuable category", ex);
        }

        return _scaleFallback?.Value ?? 0.60f;
    }

    private static bool ContainsItem(List<PrefabRef>? list, string cleanName)
    {
        if (list == null) return false;
        foreach (var prefabRef in list)
        {
            if (prefabRef == null) continue;
            var prefabName = prefabRef.PrefabName;
            if (!string.IsNullOrEmpty(prefabName) && CleanPrefabName(prefabName) == cleanName)
                return true;
        }
        return false;
    }

    private static string CleanPrefabName(string name)
    {
        var idx = name.IndexOf('(');
        return idx >= 0 ? name.Substring(0, idx).Trim() : name.Trim();
    }

    private static (float scaleMultiplier, bool shouldAdjustMass, float massMultiplier) EvaluateScale(
        PhysGrabObject physGrabObject, bool isInCart, bool isValuable, bool isEnemy, string? itemName,
        float currentScaleMultiplier, float deltaTimeSeconds, CartObjectState state)
    {
        var enabled = _enabled?.Value == true;
        var massMult = _cartMassMultiplier?.Value ?? 1f;
        var shouldAdjustMass = enabled && isInCart && Math.Abs(massMult - 1f) > float.Epsilon;

        if (!enabled || (!isValuable && !IsValuableBox(physGrabObject)) || ShouldExcludeFromScaling(isEnemy, itemName))
        {
            return (1f, shouldAdjustMass, shouldAdjustMass ? massMult : 1f);
        }

        var scaleSpeed = _scaleSpeedPerSecond?.Value ?? 0.45f;
        float target;
        if (!isInCart)
        {
            target = 1f;
        }
        else
        {
            if (state.CachedTargetScale < 0f)
                state.CachedTargetScale = GetScaleForCategory(physGrabObject);
            target = state.CachedTargetScale;
        }

        var nextScale = MoveTowards(
            ClampPositive(currentScaleMultiplier, 1f),
            target,
            scaleSpeed * Math.Max(0, deltaTimeSeconds));

        return (nextScale, shouldAdjustMass, shouldAdjustMass ? massMult : 1f);
    }

    private static bool ShouldBlockValueLoss(bool isInCart, bool isValuable)
    {
        return _enabled?.Value == true && _cartGuard?.Value == true && isInCart && isValuable;
    }

    // --- Authority helper ---

    private static bool IsHostOrSingleplayer()
    {
        return !PhotonNetwork.InRoom || PhotonNetwork.IsMasterClient;
    }

    // --- Public API called by patches ---

    internal static bool ShouldAllowValueLoss(PhysGrabObjectImpactDetector impactDetector)
    {
        if (impactDetector is null || !ShouldBlockValueLoss(impactDetector.inCart, impactDetector.isValuable)) return true;
        if (!IsHostOrSingleplayer()) return true;

        Log.InfoOnce("guard-block", "Blocked valuable value loss while item was inside C.A.R.T.");

        return false;
    }

    internal static bool ShouldAllowBreakRpc(PhysGrabObjectImpactDetector impactDetector)
    {
        if (impactDetector is null || !ShouldBlockValueLoss(impactDetector.inCart, impactDetector.isValuable)) return true;
        if (!IsHostOrSingleplayer()) return true;

        Log.InfoOnce("guard-block-rpc", "Blocked BreakRPC value loss while item was inside C.A.R.T.");

        return false;
    }

    internal static bool ShouldAllowValueSetRpc(ValuableObject valuable, float newValue)
    {
        if (valuable is null || _enabled?.Value != true || _cartGuard?.Value != true) return true;
        if (ValuableImpactRef is null || DollarValueCurrentRef is null) return true;
        if (!IsHostOrSingleplayer()) return true;

        var impact = ValuableImpactRef(valuable);
        if (impact is null || !impact.inCart || !impact.isValuable) return true;

        if (newValue < DollarValueCurrentRef(valuable))
        {
            Log.InfoOnce("guard-block-value-set", "Blocked DollarValueSetRPC value reduction while item was inside C.A.R.T.");
            return false;
        }

        return true;
    }

    internal static void RegisterCart(PhysGrabCart cart)
    {
        if (cart is null) return;
        KnownCarts.Add(cart);
    }

    internal static void RegisterObject(PhysGrabObject physGrabObject)
    {
        if (physGrabObject is null) return;
        EnsureState(physGrabObject);
    }

    internal static void UpdateObjectState(PhysGrabObject physGrabObject)
    {
        if (physGrabObject is null || _enabled?.Value != true) return;

        if (Time.time - _lastObjectStateCleanup > 15f)
        {
            _lastObjectStateCleanup = Time.time;
            var stale = new List<PhysGrabObject>();
            foreach (var kvp in ObjectStates)
                if (kvp.Key == null) stale.Add(kvp.Key!);
            foreach (var key in stale) ObjectStates.Remove(key);
        }

        var cart = FindContainingCart(physGrabObject);
        ApplyState(physGrabObject, cart is not null);

        if (cart is not null)
        {
            TryKillEnemyInCart(physGrabObject, cart);
        }
        else if (_enemyInstakill?.Value == true && IsEnemyRef is not null && IsEnemyRef(physGrabObject))
        {
            var nearbyCart = FindNearestCartInRadius(physGrabObject);
            if (nearbyCart is not null)
                TryKillEnemyInCart(physGrabObject, nearbyCart);
        }
    }

    // --- Private helpers ---

    private static void TryKillEnemyInCart(PhysGrabObject physGrabObject, PhysGrabCart cart)
    {
        if (_enemyInstakill?.Value != true || physGrabObject is null || cart is null) return;
        if (IsEnemyRef is null || EnemyRigidbodyRef is null || EnemyHealthRef is null || EnemyDeadRef is null) return;
        if (!IsEnemyRef(physGrabObject)) return;

        if (Time.time - _lastEnemyKillCleanup > 10f)
        {
            _lastEnemyKillCleanup = Time.time;
            var stale = new List<EnemyHealth>();
            foreach (var kvp in EnemyKillTimes)
                if (kvp.Key == null || Time.time - kvp.Value > 5f) stale.Add(kvp.Key!);
            foreach (var key in stale) EnemyKillTimes.Remove(key);
        }
        if (!IsHostOrSingleplayer()) return;

        var enemyRigidbody = EnemyRigidbodyRef(physGrabObject);
        var enemy = enemyRigidbody?.enemy;
        var enemyHealth = enemy is null ? null : EnemyHealthRef(enemy);
        if (enemyHealth is null || EnemyDeadRef(enemyHealth)) return;

        if (EnemyKillTimes.TryGetValue(enemyHealth, out var lastKillTime) &&
            Time.time - lastKillTime < 1f) return;

        EnemyKillTimes[enemyHealth] = Time.time;

        try
        {
            if (EnemyHealthCurrentRef is not null)
                EnemyHealthCurrentRef(enemyHealth) = 0;

            if (EnemyDeathMethod is not null)
            {
                var deathDir = cart.transform.position - physGrabObject.transform.position;
                EnemyDeathMethod.Invoke(enemyHealth, new object[] { deathDir });
                Log.Info($"Killed enemy '{physGrabObject.name}' in C.A.R.T. via EnemyHealth.Death().");
            }
            else if (EnemyHurtMethod is not null)
            {
                var currentHp = EnemyHealthCurrentRef is not null ? EnemyHealthCurrentRef(enemyHealth) : 0;
                var lethalDamage = Math.Max(currentHp + 500, 999);
                EnemyHurtMethod.Invoke(enemyHealth, new object[] { lethalDamage, cart.transform.position - physGrabObject.transform.position });
                Log.Info($"Killed enemy '{physGrabObject.name}' in C.A.R.T. via EnemyHealth.Hurt({lethalDamage}).");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to kill enemy '{physGrabObject.name}' in C.A.R.T.", ex);
        }
    }

    private static void ApplyState(PhysGrabObject physGrabObject, bool isInCart)
    {
        if (physGrabObject is null) return;
        if (IsValuableRef is null) return;

        var state = EnsureState(physGrabObject);
        var isEnemy = IsEnemyRef is not null && IsEnemyRef(physGrabObject);
        var (scaleMultiplier, shouldAdjustMass, massMult) = EvaluateScale(
            physGrabObject,
            isInCart,
            IsValuableRef(physGrabObject),
            isEnemy,
            physGrabObject.name,
            state.ScaleMultiplier,
            Time.deltaTime,
            state);

        var scaleChanged = Math.Abs(scaleMultiplier - state.ScaleMultiplier) > 0.001f;
        state.ScaleMultiplier = scaleMultiplier;
        physGrabObject.transform.localScale = state.OriginalScale * scaleMultiplier;

        if (scaleChanged)
        {
            var rb = RbRef?.Invoke(physGrabObject);
            if (rb != null)
            {
                rb.ResetCenterOfMass();
                rb.ResetInertiaTensor();
            }
        }

        if (shouldAdjustMass)
        {
            physGrabObject.OverrideMass(massMult, 0.25f);
        }
        else if (scaleChanged || !isInCart)
        {
            physGrabObject.ResetMass();
        }

        if (!isInCart && scaleMultiplier >= 1f)
        {
            physGrabObject.transform.localScale = state.OriginalScale;
            ObjectStates.Remove(physGrabObject);
        }

        if (isInCart && scaleMultiplier < 1f)
        {
            Log.DebugOnce("scaling-active", "Applied smooth C.A.R.T. scaling to valuable objects.");
        }
    }

    private static CartObjectState EnsureState(PhysGrabObject physGrabObject)
    {
        if (!ObjectStates.TryGetValue(physGrabObject, out var state))
        {
            state = new CartObjectState(physGrabObject.transform.localScale);
            ObjectStates.Add(physGrabObject, state);
        }

        return state;
    }

    private static PhysGrabCart? FindContainingCart(PhysGrabObject physGrabObject)
    {
        if (ItemsInCartRef is null) return null;

        KnownCarts.RemoveWhere(cart => (object)cart == null || !cart);
        foreach (var cart in KnownCarts)
        {
            var items = ItemsInCartRef(cart);
            if (items is not null && items.Contains(physGrabObject)) return cart;
        }

        return null;
    }

    private static PhysGrabCart? FindNearestCartInRadius(PhysGrabObject physGrabObject)
    {
        var radius = _enemyKillRadius?.Value ?? 0f;
        if (radius <= 0f) return null;

        var radiusSq = radius * radius;
        var pos = physGrabObject.transform.position;
        PhysGrabCart? nearest = null;
        var nearestDistSq = float.MaxValue;

        KnownCarts.RemoveWhere(cart => (object)cart == null || !cart);
        foreach (var cart in KnownCarts)
        {
            var distSq = (cart.transform.position - pos).sqrMagnitude;
            if (distSq < radiusSq && distSq < nearestDistSq)
            {
                nearest = cart;
                nearestDistSq = distSq;
            }
        }

        return nearest;
    }

    private sealed class CartObjectState
    {
        public CartObjectState(Vector3 originalScale)
        {
            OriginalScale = originalScale;
            ScaleMultiplier = 1f;
            CachedTargetScale = -1f;
        }

        public Vector3 OriginalScale { get; }
        public float ScaleMultiplier { get; set; }
        public float CachedTargetScale { get; set; }
    }
}
