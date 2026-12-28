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

    public void View (ICardModel card, string customText = null)
    {
        if (card == null)
        {
            Reset();
            return;
        }

        bool isMaxLevel = card.NoneGameLevel >= card.MaxNoneGameLevel;
        bool showSlider = card.IsOpen && !isMaxLevel;

        string text = customText;

        if (text == null)
        {
            text = isMaxLevel
                ? string.Empty
                : $"{card.ItemEXP}/{card.EXPForNextLevel}";
        }
        else if (isMaxLevel)
        {
            text = string.Empty;
        }

        Render(card.ItemEXP, card.EXPForNextLevel, showSlider, text);
    }

    public void Render (float current, float max, bool isOpen, string progressText)
    {
        this.SetActive(isOpen);

        if (!isOpen)
            return;

        _slider.minValue = 0;
        _slider.maxValue = Mathf.Max(max, 1f);
        _slider.value = current;

        if (_progressText != null)
            _progressText.text = progressText;
    }

    public void Reset ()
    {
        this.SetActive(false);

        if (_slider != null)
        {
            _slider.minValue = 0;
            _slider.maxValue = 0;
            _slider.value = 0;
        }

        if (_progressText != null)
            _progressText.text = string.Empty;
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