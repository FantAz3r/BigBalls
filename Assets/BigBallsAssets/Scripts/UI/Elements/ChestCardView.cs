using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestCardView : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _amountText;
    [SerializeField] private RectTransform _newText;
    [SerializeField] private Slider _itemExpSlider;
    [SerializeField] private Image _rarityBackground;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _rectTransform;

    [Header("Rarity Colors")]
    [SerializeField] private Color _commonColor = Color.gray;
    [SerializeField] private Color _rareColor = Color.blue;
    [SerializeField] private Color _epicColor = Color.magenta;
    [SerializeField] private Color _legendaryColor = Color.yellow;
    [SerializeField] private Color _goldColor = Color.yellow;

    [Header("EXP Animation")]
    [SerializeField] private float _expFillDuration = 0.5f;

    private ICardModel _currentCard;
    private Tween _expTween;

    public RectTransform RectTransform => _rectTransform;
    public CanvasGroup CanvasGroup => _canvasGroup;

    private void OnDisable()
    {
        _expTween?.Kill();

        if (_currentCard != null)
        {
            _currentCard.Changed -= OnExpAdded;
            _currentCard = null;
        }
    }

    public void RenderCard(ICardModel cardModel) => RenderCard(cardModel, 1);

    public void RenderCard(ICardModel cardModel, int count, bool isOpen = false)
    {
        this.SetActive(true);

        if (_currentCard != null)
            _currentCard.Changed -= OnExpAdded;

        _currentCard = cardModel;
        cardModel.Changed += OnExpAdded;

        _iconImage.sprite = cardModel.Config.Icon;
        _amountText.text = $"x{count}";

        _newText.SetActive(isOpen);

        _itemExpSlider.Enable();
        _itemExpSlider.maxValue = cardModel.EXPForNextLevel;

        float startExp = _itemExpSlider.value;
        _itemExpSlider.value = startExp;

        SetRarityColor(cardModel.Config.Rarity);

        _canvasGroup.alpha = 0f;
        _rectTransform.localScale = Vector3.zero;
    }

    public void RenderGold(Sprite sprite, int amount)
    {
        this.Enable();

        if (_currentCard != null)
        {
            _currentCard.Changed -= OnExpAdded;
            _currentCard = null;
        }

        _iconImage.sprite = sprite;
        _amountText.text = $"+{amount}";

        _newText.Disable();
        _itemExpSlider.Disable();

        SetRarityColor(Rarity.Common, true);

        _canvasGroup.alpha = 0f;
    }

    private void SetRarityColor(Rarity rarity, bool isGold = false)
    {
        Color color = rarity switch
        {
            Rarity.Common => _commonColor,
            Rarity.Rare => _rareColor,
            Rarity.Epic => _epicColor,
            Rarity.Legendary => _legendaryColor,
            _ => _commonColor
        };

        if (isGold)
            color = _goldColor;

        if (_rarityBackground != null)
            _rarityBackground.color = color;
    }

    public Sequence CreateAppearAnimation(float delay = 0f)
    {
        Sequence sequence = DOTween.Sequence();

        if (delay > 0f)
            sequence.AppendInterval(delay);

        sequence.Append(_canvasGroup.DOFade(1f, 0.3f));
        sequence.Join(_rectTransform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));
        sequence.SetUpdate(true);
        return sequence;
    }

    public Sequence CreateCollectAnimation(Transform targetTransform, float duration = 0.5f)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_rectTransform.DOMove(targetTransform.position, duration).SetEase(Ease.InBack));
        sequence.Join(_rectTransform.DOScale(0.5f, duration));
        sequence.Join(_canvasGroup.DOFade(0f, duration * 0.8f));
        sequence.SetUpdate(true);
        return sequence;
    }

    public Sequence CreateUpgradeAnimation(ICardModel cardModel)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_rectTransform.DOScale(1.2f, 0.2f).SetEase(Ease.OutQuad));
        sequence.Append(_rectTransform.DOScale(1f, 0.2f).SetEase(Ease.InQuad));
        sequence.SetUpdate(true);
        sequence.AppendCallback(() => RenderCard(cardModel));

        return sequence;
    }

    private void OnExpAdded(ICardModel card)
    {
        AnimateExpTo(card.ItemEXP);
    }

    private void AnimateExpTo(float targetExp)
    {
        _expTween?.Kill();

        float clamped = Mathf.Clamp(targetExp, _itemExpSlider.minValue, _itemExpSlider.maxValue);

        _expTween = _itemExpSlider
            .DOValue(clamped, _expFillDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);
    }
}