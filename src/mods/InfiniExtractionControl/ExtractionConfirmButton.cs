using UnityEngine;

namespace InfiniExtractionControl;

internal sealed class ExtractionConfirmButton : MonoBehaviour
{
    private ExtractionPoint? _extractionPoint;
    private float _nextAllowedClickAt;

    public void Bind(ExtractionPoint extractionPoint)
    {
        _extractionPoint = extractionPoint;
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
        if (_extractionPoint is null || Time.time < _nextAllowedClickAt)
        {
            return;
        }

        _nextAllowedClickAt = Time.time + 0.5f;
        InfiniExtractionControlPlugin.Confirm(_extractionPoint);
    }
}
