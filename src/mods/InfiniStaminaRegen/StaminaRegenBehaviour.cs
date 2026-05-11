using UnityEngine;

namespace InfiniStaminaRegen;

internal sealed class StaminaRegenBehaviour : MonoBehaviour
{
    internal PlayerController? PlayerController;

    private void Update()
    {
        if (PlayerController != null)
            InfiniStaminaRegenPlugin.Tick(PlayerController, Time.deltaTime);
    }
}
