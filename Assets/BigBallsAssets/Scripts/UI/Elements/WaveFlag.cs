using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WaveFlag : MonoBehaviour
{
    [SerializeField] private Image _flagImage;
    [SerializeField] private Image _bossImage;
    [SerializeField] private float _pulseDuration = 0.6f;
    [SerializeField] private Color _activeColor = Color.yellow;
    [SerializeField] private Color _inactiveColor = Color.white;
    [SerializeField] private Vector2 _shakeStrength = new Vector2(10f, 0f);
    [SerializeField] private int _shakeVibrato = 10;
    [SerializeField] private float _shakeElasticity = 0.5f;

    private bool _isActivated;
    private Tween _colorTween;
    private Tween _shakeTween;
    private RectTransform _rectTransform;

    private void Awake ()
    {
        _isActivated = false;

        if (_colorTween != null && _colorTween.IsActive())
            _colorTween.Kill();

        if (_shakeTween != null && _shakeTween.IsActive())
            _shakeTween.Kill();

        if (_flagImage != null)
        {
            _flagImage.color = _inactiveColor;
        }

        _rectTransform = GetComponent<RectTransform>();

        if (_rectTransform)
            _rectTransform.anchoredPosition = Vector2.zero;
    }

    public void ActivateEffect ()
    {
        if (_isActivated)
            return;

        _isActivated = true;

        if (_colorTween != null && _colorTween.IsActive())
            _colorTween.Kill();

        if (_shakeTween != null && _shakeTween.IsActive())
            _shakeTween.Kill();

        Image targetImage = _flagImage.transform.ActiveInHierarchy() ? _flagImage : _bossImage;
        RectTransform imageRect = (RectTransform) targetImage.transform;

        if (imageRect != null)
        {
            _shakeTween = imageRect.DOPunchAnchorPos(new Vector2(_shakeStrength.x, _shakeStrength.y), _pulseDuration, _shakeVibrato, _shakeElasticity)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    imageRect.anchoredPosition = Vector2.zero;
                });
        }

        if (_flagImage != null)
        {
            _colorTween = _flagImage.DOColor(_activeColor, _pulseDuration).SetEase(Ease.OutCubic);
        }
    }

    public void EnableBossImage()
    {
        _flagImage.Disable();
        _bossImage.Enable();
    }
}