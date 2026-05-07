using UnityEngine;

namespace REPOSuite.Plugin.Extraction;

internal sealed class ExtractionConfirmButton : MonoBehaviour
{
    private ExtractionPoint? _extractionPoint;
    private ExtractionControlModule? _module;
    private float _nextAllowedClickAt;

    public void Bind(ExtractionPoint extractionPoint, ExtractionControlModule module)
    {
        _extractionPoint = extractionPoint;
        _module = module;
    }

    private void OnMouseDown()
    {
        TryConfirm();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerAvatar>() is not null)
        {
            TryConfirm();
        }
    }

    private void TryConfirm()
    {
        if (_extractionPoint is null || _module is null || Time.time < _nextAllowedClickAt)
        {
            return;
        }

        _nextAllowedClickAt = Time.time + 0.5f;
        _module.Confirm(_extractionPoint);
    }
}
