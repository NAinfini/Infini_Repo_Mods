using UnityEngine;

namespace InfiniHealthRegen;

internal sealed class HealthRegenBehaviour : MonoBehaviour
{
    internal PlayerHealth? PlayerHealth;

    private void Update()
    {
        if (PlayerHealth != null)
            InfiniHealthRegenPlugin.Tick(PlayerHealth, Time.deltaTime);
    }
}
