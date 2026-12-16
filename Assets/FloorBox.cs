using UnityEngine;
using DG.Tweening;

public class FloorBox : MonoBehaviour
{
    private Vector3 _initialLocalPosition;
    private bool _initialized;

    private void Awake()
    {
        _initialLocalPosition = transform.localPosition;
        _initialized = true;
    }

    public void Shake(float duration, float strength = 0.3f, int vibrato = 20, System.Action onComplete = null)
    {
        transform.DOShakePosition(duration, strength: strength, vibrato: vibrato)
                 .OnComplete(() => onComplete?.Invoke());
    }

    public void Fall(float depth, float duration, System.Action onComplete = null)
    {
        transform.DOLocalMoveY(transform.localPosition.y - depth, duration)
                 .SetEase(Ease.InQuad)
                 .OnComplete(() =>
                 {
                     gameObject.SetActive(false);
                     onComplete?.Invoke();
                 });
    }

    public void ResetBox()
    {
        transform.DOKill();

        if (_initialized == false)
        {
            _initialLocalPosition = transform.localPosition;
            _initialized = true;
        }

        transform.localPosition = _initialLocalPosition;
        gameObject.SetActive(true);
    }
}