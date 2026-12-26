using DG.Tweening;
using UnityEngine;

public class PulseScale : MonoBehaviour
{
    [Header("Pulse settings")]
    [SerializeField] private float _scaleMultiplier = 1.2f;
    [SerializeField] private float _duration = 0.5f;
    [SerializeField] private Ease _ease = Ease.InOutSine;

    private Vector3 _originalScale;

    private void OnEnable()
    {
        _originalScale = transform.localScale;

        transform.DOScale(_originalScale * _scaleMultiplier, _duration)
            .SetEase(_ease)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = _originalScale;
    }
}