using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private TMP_Text _progressText;

    [Header("Punch")]
    [SerializeField] private float _punchStrength = 10f;
    [SerializeField] private float _punchDuration = 0.3f;
    [SerializeField] private int _punchVibrato = 10;
    [SerializeField] private float _punchElasticity = 0.5f;

    private RectTransform _sliderRect;
    private Vector2 _originPos;
    private bool _hasOrigin;
    private Tween _punchTween;

    private void Awake ()
    {
        _sliderRect = _slider.transform as RectTransform;
    }

    private void OnDestroy ()
    {
        _punchTween?.Kill();
    }

    public void Render (float current, float max, bool isOpen, string progressText)
    {
        this.SetActive(isOpen);

        if (!isOpen)
            return;

        _slider.minValue = 0;
        _slider.maxValue = max;
        _slider.value = current;

        if (_progressText != null)
            _progressText.text = progressText;
    }

    public void NotEnoughExp ()
    {
        if (_sliderRect == null)
            return;

        if (_punchTween == null || !_punchTween.IsActive())
        {
            _originPos = _sliderRect.anchoredPosition;
            _hasOrigin = true;
        }

        _punchTween?.Kill();

        if (_hasOrigin)
            _sliderRect.anchoredPosition = _originPos;

        _punchTween = _sliderRect
            .DOPunchAnchorPos(new Vector2(_punchStrength, 0f), _punchDuration, _punchVibrato, _punchElasticity)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                _sliderRect.anchoredPosition = _originPos;
                _hasOrigin = false;
            });
    }
}