using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.ShrinkCart;
using System.Collections.Generic;
using System.Reflection;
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
    private static ConfigEntry<bool>? _onlyValuables;
    private static ConfigEntry<float>? _targetScaleMultiplier;
    private static ConfigEntry<float>? _minimumScaleMultiplier;
    private static ConfigEntry<float>? _scaleSpeedPerSecond;
    private static ConfigEntry<bool>? _adjustMass;
    private static ConfigEntry<float>? _massMultiplier;
    private static ConfigEntry<bool>? _enemyInstakill;
    private static ConfigEntry<float>? _enemyKillCooldownSeconds;
    private static readonly Dictionary<PhysGrabObject, CartObjectState> ObjectStates = new();
    private static readonly Dictionary<EnemyHealth, float> EnemyKillTimes = new();
    private static readonly AccessTools.FieldRef<PhysGrabCart, List<PhysGrabObject>> ItemsInCartRef =
        AccessTools.FieldRefAccess<PhysGrabCart, List<PhysGrabObject>>("itemsInCart");

    private static readonly AccessTools.FieldRef<PhysGrabObject, bool> IsValuableRef =
        AccessTools.FieldRefAccess<PhysGrabObject, bool>("isValuable");

    private static readonly AccessTools.FieldRef<PhysGrabObject, bool> IsEnemyRef =
        AccessTools.FieldRefAccess<PhysGrabObject, bool>("isEnemy");

    private static readonly AccessTools.FieldRef<PhysGrabObject, EnemyRigidbody> EnemyRigidbodyRef =
        AccessTools.FieldRefAccess<PhysGrabObject, EnemyRigidbody>("enemyRigidbody");

    private static readonly AccessTools.FieldRef<Enemy, EnemyHealth> EnemyHealthRef =
        AccessTools.FieldRefAccess<Enemy, EnemyHealth>("Health");

    private static readonly AccessTools.FieldRef<EnemyHealth, bool> EnemyDeadRef =
        AccessTools.FieldRefAccess<EnemyHealth, bool>("dead");

    private static readonly MethodInfo EnemyDeathMethod =
        AccessTools.Method(typeof(EnemyHealth), "Death");

    private static bool _loggedGuard;
    private static bool _loggedScaling;
    private static bool _loggedEnemyKill;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniShrinkCart", "Enabled", true, "Enable verified Shrink Cart behavior.");
        _cartGuard = Config.Bind("InfiniShrinkCart", "CartGuard", true, "Prevent valuable value loss while inside a C.A.R.T.");
        _onlyValuables = Config.Bind("InfiniShrinkCart", "OnlyValuables", true, "Only shrink valuables inside C.A.R.T.");
        _targetScaleMultiplier = Config.Bind("InfiniShrinkCart", "TargetScaleMultiplier", 0.5f, new ConfigDescription("Scale multiplier applied while an object is inside C.A.R.T.", new AcceptableValueRange<float>(0.1f, 1f)));
        _minimumScaleMultiplier = Config.Bind("InfiniShrinkCart", "MinimumScaleMultiplier", 0.25f, new ConfigDescription("Smallest allowed scale multiplier.", new AcceptableValueRange<float>(0.1f, 1f)));
        _scaleSpeedPerSecond = Config.Bind("InfiniShrinkCart", "ScaleSpeedPerSecond", 2f, new ConfigDescription("How quickly objects shrink or restore.", new AcceptableValueRange<float>(0.1f, 20f)));
        _adjustMass = Config.Bind("InfiniShrinkCart", "AdjustMass", false, "Adjust mass while objects are shrunk inside C.A.R.T.");
        _massMultiplier = Config.Bind("InfiniShrinkCart", "MassMultiplier", 0.5f, new ConfigDescription("Mass multiplier while mass adjustment is enabled.", new AcceptableValueRange<float>(0.1f, 2f)));
        _enemyInstakill = Config.Bind("InfiniShrinkCart", "EnemyInstakill", true, "Kill enemies placed inside C.A.R.T. using the game's verified EnemyHealth.Death flow.");
        _enemyKillCooldownSeconds = Config.Bind("InfiniShrinkCart", "EnemyKillCooldownSeconds", 1f, new ConfigDescription("Minimum time between repeated C.A.R.T. kill attempts for the same enemy.", new AcceptableValueRange<float>(0f, 10f)));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniShrinkCartPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static bool ShouldAllowValueLoss(PhysGrabObjectImpactDetector impactDetector)
    {
        if (impactDetector is null || !CreatePolicy().ShouldBlockValueLoss(impactDetector.inCart, impactDetector.isValuable))
        {
            return true;
        }

        if (!_loggedGuard)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Blocked valuable value loss while item was inside C.A.R.T.");
            _loggedGuard = true;
        }

        return false;
    }

    internal static void TickCart(PhysGrabCart cart)
    {
        if (cart is null || _enabled?.Value != true)
        {
            return;
        }

        var inCart = new HashSet<PhysGrabObject>();
        foreach (var item in ItemsInCartRef(cart))
        {
            if (item is null)
            {
                continue;
            }

            inCart.Add(item);
            ApplyState(item, isInCart: true);
            TryKillEnemyInCart(item, cart);
        }

        var trackedObjects = new List<PhysGrabObject>(ObjectStates.Keys);
        foreach (var trackedObject in trackedObjects)
        {
            if (!inCart.Contains(trackedObject))
            {
                ApplyState(trackedObject, isInCart: false);
            }
        }
    }

    private static void TryKillEnemyInCart(PhysGrabObject physGrabObject, PhysGrabCart cart)
    {
        if (_enemyInstakill?.Value != true || physGrabObject is null || cart is null || !IsEnemyRef(physGrabObject))
        {
            return;
        }

        var enemyRigidbody = EnemyRigidbodyRef(physGrabObject);
        var enemy = enemyRigidbody?.enemy;
        var enemyHealth = enemy is null ? null : EnemyHealthRef(enemy);
        if (enemyHealth is null || EnemyDeadRef(enemyHealth))
        {
            return;
        }

        if (EnemyKillTimes.TryGetValue(enemyHealth, out var lastKillTime) &&
            Time.time - lastKillTime < (_enemyKillCooldownSeconds?.Value ?? 1f))
        {
            return;
        }

        EnemyKillTimes[enemyHealth] = Time.time;
        EnemyDeathMethod.Invoke(enemyHealth, new object[] { cart.transform.position - physGrabObject.transform.position });

        if (!_loggedEnemyKill)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Killed enemy placed inside C.A.R.T. through EnemyHealth.Death.");
            _loggedEnemyKill = true;
        }
    }

    private static void ApplyState(PhysGrabObject physGrabObject, bool isInCart)
    {
        if (physGrabObject is null)
        {
            return;
        }

        if (!ObjectStates.TryGetValue(physGrabObject, out var state))
        {
            state = new CartObjectState(physGrabObject.transform.localScale);
            ObjectStates.Add(physGrabObject, state);
        }

        var policy = CreatePolicy();
        var result = policy.Evaluate(
            isInCart,
            IsValuableRef(physGrabObject),
            state.ScaleMultiplier,
            Time.deltaTime);

        state.ScaleMultiplier = result.ScaleMultiplier;
        physGrabObject.transform.localScale = state.OriginalScale * result.ScaleMultiplier;

        if (result.ShouldAdjustMass)
        {
            physGrabObject.OverrideMass(result.MassMultiplier, 0.25f);
        }
        else
        {
            physGrabObject.ResetMass();
        }

        if (!isInCart && result.ScaleMultiplier >= 1f)
        {
            physGrabObject.transform.localScale = state.OriginalScale;
            ObjectStates.Remove(physGrabObject);
        }

        if (!_loggedScaling && isInCart && result.ScaleMultiplier < 1f)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied smooth C.A.R.T. scaling to valuable objects.");
            _loggedScaling = true;
        }
    }

    private static ShrinkCartPolicy CreatePolicy()
    {
        return new ShrinkCartPolicy(
            _enabled?.Value == true,
            _onlyValuables?.Value != false,
            _targetScaleMultiplier?.Value ?? 0.5f,
            _minimumScaleMultiplier?.Value ?? 0.25f,
            _scaleSpeedPerSecond?.Value ?? 2f,
            _adjustMass?.Value == true,
            _massMultiplier?.Value ?? 0.5f,
            _cartGuard?.Value == true);
    }

    private sealed class CartObjectState
    {
        public CartObjectState(Vector3 originalScale)
        {
            OriginalScale = originalScale;
            ScaleMultiplier = 1f;
        }

        public Vector3 OriginalScale { get; }

        public float ScaleMultiplier { get; set; }
    }
}
