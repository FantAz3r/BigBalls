using BigBalls.Services;
using BigBalls.UI;
using DG.Tweening;
using System;
using UnityEngine;
using VContainer;

public class PopupWindow : WindowBase
{
    private const float ViewDuration = 0.5f;
    private const float CloseDuration = 0.25f;
    private const float TargetScale = 1f;

    public enum AnimationMode
    {
        Scale,
        Fade,
        Rise,
        ScaleFade,
    }

    [Header("Animation")]
    [SerializeField] private AnimationMode _animationMode = AnimationMode.Scale;
    [SerializeField] private float _riseOffset = 100f;
    [SerializeField] private bool _useUnscaledTime = true;

    [SerializeField] private CanvasGroup _canvasGroup;

    private IInputService _inputService;
    private SoundSpawner _soundSpawner;

    private Tween _scaleTween;
    private Tween _fadeTween;
    private Tween _moveTween;

    private Vector2 _initialAnchoredPosition;
    private bool _initialCaptured;

    public event Action Closed;


    [Inject]
    public void Construct(SoundSpawner soundSpawner, InputServiceAdapter inputService)
    {
        _inputService = inputService.Get();
        _soundSpawner = soundSpawner;
    }

    private void Awake() => CaptureInitialState();

    private void OnDestroy() => KillTweens();


    public override void Open()
    {
        CaptureInitialState();
        KillTweens();
        ResetToTargetState();
        base.Open();

        _soundSpawner.Spawn(SoundType.OpenPanel);
        _inputService.DisableCamera();

        PlayOpenAnimation();
    }

    public override void Close(bool foreClose = false)
    {
        _inputService.EnableCamera();

        if (foreClose)
        {
            KillTweens();
            base.Close(foreClose);
            return;
        }

        KillTweens();
        _soundSpawner.Spawn(SoundType.ClosePanel);

        PlayCloseAnimation(BuildCloseCallback());
    }


    private void PlayOpenAnimation()
    {
        switch (_animationMode)
        {
            case AnimationMode.Scale:
                OpenScale();
                break;
            case AnimationMode.Fade:
                OpenFade();
                break;
            case AnimationMode.Rise:
                OpenRise();
                break;
            case AnimationMode.ScaleFade:
                OpenScaleFade();
                break;
        }
    }

    private void OpenScale()
    {
        transform.localScale = Vector3.zero;
        _scaleTween = transform
            .DOScale(TargetScale, ViewDuration)
            .SetEase(Ease.OutBounce)
            .SetUpdate(_useUnscaledTime);
    }

    private void OpenFade()
    {
        if (_canvasGroup == null)
            return;

        _canvasGroup.alpha = 0f;
        _fadeTween = _canvasGroup
            .DOFade(1f, ViewDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(_useUnscaledTime);
    }

    private void OpenRise()
    {
        SetAlpha(0f);
        SetOffsetPosition(-_riseOffset);
        PlayMoveTween(_initialAnchoredPosition, Ease.OutBack, ViewDuration);
        PlayFadeTween(1f, Ease.OutQuad, ViewDuration);
    }

    private void OpenScaleFade()
    {
        transform.localScale = Vector3.zero;
        SetAlpha(0f);

        _scaleTween = transform
            .DOScale(TargetScale, ViewDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(_useUnscaledTime);

        PlayFadeTween(1f, Ease.OutQuad, ViewDuration);
    }

    private void PlayCloseAnimation(System.Action onFinished)
    {
        switch (_animationMode)
        {
            case AnimationMode.Scale:
                CloseScale(onFinished);
                break;
            case AnimationMode.Fade:
                CloseFade(onFinished);
                break;
            case AnimationMode.Rise:
                CloseRise(onFinished);
                break;
            case AnimationMode.ScaleFade:
                CloseScaleFade(onFinished);
                break;
        }
    }

    private void CloseScale(System.Action onFinished)
    {
        _scaleTween = transform
            .DOScale(Vector3.zero, CloseDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(_useUnscaledTime)
            .OnComplete(() => onFinished())
            .OnKill(() => onFinished());
    }

    private void CloseFade(System.Action onFinished)
    {
        if (_canvasGroup == null)
        {
            onFinished();
            return;
        }

        _fadeTween = _canvasGroup
            .DOFade(0f, CloseDuration)
            .SetEase(Ease.InQuad)
            .SetUpdate(_useUnscaledTime)
            .OnComplete(() => onFinished())
            .OnKill(() => onFinished());
    }

    private void CloseRise(System.Action onFinished)
    {
        if (_canvasGroup != null)
        {
            _fadeTween = _canvasGroup
                .DOFade(0f, CloseDuration)
                .SetEase(Ease.InQuad)
                .SetUpdate(_useUnscaledTime)
                .OnComplete(() => onFinished())
                .OnKill(() => onFinished());
        }
        else if (transform is RectTransform)
        {
            PlayMoveTween(
                _initialAnchoredPosition + new Vector2(0f, -_riseOffset),
                Ease.InBack,
                CloseDuration,
                onFinished);
        }
        else
        {
            onFinished();
        }

        if (transform is RectTransform)
            PlayMoveTween(_initialAnchoredPosition + new Vector2(0f, -_riseOffset), Ease.InBack, CloseDuration);
    }

    private void CloseScaleFade(System.Action onFinished)
    {
        _scaleTween = transform
            .DOScale(Vector3.zero, CloseDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(_useUnscaledTime)
            .OnComplete(() => onFinished())
            .OnKill(() => onFinished());

        if (_canvasGroup != null)
            PlayFadeTween(0f, Ease.InQuad, CloseDuration);
    }

    private System.Action BuildCloseCallback()
    {
        bool closed = false;
        return () =>
        {
            if (closed)
                return;

            closed = true;
            base.Close();
            Closed?.Invoke();
        };
    }

    private void PlayMoveTween(Vector2 target, Ease ease, float duration, System.Action onFinished = null)
    {
        if ((transform is RectTransform rt) == false)
            return;

        _moveTween = rt
            .DOAnchorPos(target, duration)
            .SetEase(ease)
            .SetUpdate(_useUnscaledTime);

        if (onFinished != null)
        {
            _moveTween.OnComplete(() => onFinished())
                       .OnKill(() => onFinished());
        }
    }

    private void PlayFadeTween(float target, Ease ease, float duration)
    {
        if (_canvasGroup == null)
            return;

        _fadeTween = _canvasGroup
            .DOFade(target, duration)
            .SetEase(ease)
            .SetUpdate(_useUnscaledTime);
    }

    private void SetAlpha(float value)
    {
        if (_canvasGroup != null)
            _canvasGroup.alpha = value;
    }

    private void SetOffsetPosition(float yOffset)
    {
        if (transform is RectTransform rt)
            rt.anchoredPosition = _initialAnchoredPosition + new Vector2(0f, yOffset);
    }

    private void ResetToTargetState()
    {
        transform.localScale = Vector3.one * TargetScale;
        SetAlpha(1f);
        if (transform is RectTransform rt)
            rt.anchoredPosition = _initialAnchoredPosition;
    }

    private void CaptureInitialState()
    {
        if (_initialCaptured) return;
        _initialAnchoredPosition = (transform as RectTransform)?.anchoredPosition ?? Vector2.zero;
        _initialCaptured = true;
    }

    private void KillTweens()
    {
        _scaleTween?.Kill();
        _fadeTween?.Kill();
        _moveTween?.Kill();
        _scaleTween = _fadeTween = _moveTween = null;
    }
}