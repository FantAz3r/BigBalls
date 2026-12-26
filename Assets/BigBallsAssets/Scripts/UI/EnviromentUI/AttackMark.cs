using DG.Tweening;
using UnityEngine;

public class AttackMark : MonoBehaviour
{
    [SerializeField] private float _appearDuration = 0.2f;
    [SerializeField] private float _fadeDuration = 0.15f;
    [SerializeField] private float _pulseScale = 1.15f;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Tween _appearTween;
    private Tween _pulseTween;
    private Tween _fadeTween;

    private void Awake ()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Show (Vector3 worldPosition)
    {
        KillTweens();

        transform.position = worldPosition;

        Vector3 baseScale = transform.localScale;

        _rectTransform.localScale = Vector3.zero;
        _canvasGroup.alpha = 0f;

        gameObject.SetActive(true);

        _appearTween = DOTween.Sequence()
            .Join(_rectTransform.DOScale(baseScale, _appearDuration).SetEase(Ease.OutBack))
            .Join(_canvasGroup.DOFade(1f, _appearDuration).SetEase(Ease.OutQuad))
            .OnComplete(() => StartPulse(baseScale));
    }

    public void Show (Vector3 worldPosition, float radius)
    {
        transform.localScale = Vector3.one * (radius * 2f);
        Show(worldPosition);
    }

    private void StartPulse (Vector3 baseScale)
    {
        _pulseTween = _rectTransform
            .DOScale(baseScale * _pulseScale, 0.35f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void Hide ()
    {
        KillTweens();

        _fadeTween = DOTween.Sequence()
            .Join(_canvasGroup.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad))
            .Join(_rectTransform.DOScale(_rectTransform.localScale * 1.3f, _fadeDuration).SetEase(Ease.InBack))
            .OnComplete(() => gameObject.SetActive(false));
    }

    private void KillTweens ()
    {
        _appearTween?.Kill();
        _pulseTween?.Kill();
        _fadeTween?.Kill();
        _appearTween = _pulseTween = _fadeTween = null;
    }

    private void OnDisable ()
    {
        KillTweens();
    }
}