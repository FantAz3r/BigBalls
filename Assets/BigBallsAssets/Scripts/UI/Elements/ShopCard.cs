using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using BigBalls.Localization;
using BigBalls.Services;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class ShopCard : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Image _slotImage;
    [SerializeField] private Image _glow;

    [SerializeField] private SerializedDictionary<Rarity, Color> _rarityColors = new SerializedDictionary<Rarity, Color>();
    [SerializeField] private float _glowAlpha = 0.6f;

    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _buyText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _description;
    [SerializeField] private TMP_Text _price;
    [SerializeField] private Button _buyButton;
    [SerializeField] private RectTransform _statsParent;

    [Header("panels & states ")]
    [SerializeField] private RectTransform _buyedPanel;

    [Header("Exp & amount")]
    [SerializeField] private Slider _expSlider;
    [SerializeField] private TMP_Text _expText;
    [SerializeField] private TMP_Text _amountText;

    [Header("Appear Animation")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private float _appearDuration = 0.3f;
    [SerializeField] private float _appearStartScale = 0.7f;

    private ICardModel _card;
    private ShopOffer _offer;
    private IPoolService _poolService;
    private GlobalWallet _globalWallet;
    private StatTextHolder _statTextHolderPrefab;
    private List<StatTextHolder> _statTextHolders = new();
    private Tween _appearTween;
    private bool _isPurchased;

    private Action<ICardModel, ShopCard> _artefactAction;
    private Action<ShopOffer, ShopCard> _equipmentAction;

    [Inject]
    public void Construct(IPoolService poolService, IResourceLoader resourceLoader, GlobalWallet globalWallet)
    {
        _poolService = poolService;
        _globalWallet = globalWallet;
        _statTextHolderPrefab = resourceLoader.Load<StatTextHolder>();
    }

    private void OnEnable()
    {
        _buyButton.onClick.AddListener(OnClick);
        if (_globalWallet != null)
            _globalWallet.OnValueChange += UpdatePriceColor;
    }

    private void OnDisable()
    {
        _buyButton.onClick.RemoveListener(OnClick);
        if (_globalWallet != null)
            _globalWallet.OnValueChange -= UpdatePriceColor;
    }

    public void Render(ICardModel card, Action<ICardModel, ShopCard> action)
    {
        ResetState();
        _card = card;
        _artefactAction = action;

        RenderCardData(card);
        RenderPrice(card.Price);
        RenderExp(card.ItemEXP, card.EXPForNextLevel);
        RenderStats(card);

        if (_buyText)
            _buyText.text = _card.IsOpen ? TextLocalizator.Upgrade : TextLocalizator.Buy;

        if (card.NoneGameLevel >= card.MaxNoneGameLevel)
            MarkAsBought();
    }

    public void Render(ShopOffer offer, Action<ShopOffer, ShopCard> action)
    {
        ResetState();
        _offer = offer;
        _equipmentAction = action;

        RenderCardData(offer.Card);
        RenderPrice(offer.Price);
        RenderExp(offer.Card.ItemEXP, offer.Card.EXPForNextLevel);
        RenderAmount(offer.Amount);
        RenderStats(offer.Card);

        if (offer.IsPurchased)
            MarkAsBought();
    }

    public void OnPurchaseComplete(ICardModel card)
    {
        if (card is not ArtefactModel)
        {
            MarkAsBought();
            return;
        }

        if (_buyText)
            _buyText.text = _card.IsOpen ? TextLocalizator.Upgrade : TextLocalizator.Buy;

        RenderExp(card.ItemEXP, card.EXPForNextLevel);
        RenderStats(card);

        if (card.NoneGameLevel >= card.MaxNoneGameLevel)
            MarkAsBought();
    }

    public void ResetState()
    {
        _card = null;
        _offer = null;
        _artefactAction = null;
        _equipmentAction = null;
        _isPurchased = false;

        if (_buyText)
            _buyText.text = string.Empty;
        if (_buyedPanel)
            _buyedPanel.SetActive(false);
        if (_buyButton)
            _buyButton.interactable = true;
        if (_expSlider)
            _expSlider.value = 0;
        if (_expText)
            _expText.text = "0/0";

        ResrtStats();
    }

    public Tween PlayAppear(float delay = 0f)
    {
        _appearTween?.Kill();

        transform.localScale = Vector3.one * _appearStartScale;

        if (_canvasGroup != null)
            _canvasGroup.alpha = 0f;

        Sequence seq = DOTween.Sequence().SetUpdate(true);

        if (delay > 0f)
            seq.AppendInterval(delay);

        seq.Append(_rectTransform.DOScale(Vector3.one, _appearDuration).SetEase(Ease.OutBack));

        if (_canvasGroup != null)
            seq.Join(_canvasGroup.DOFade(1f, _appearDuration * 0.7f).SetEase(Ease.OutQuad));

        _appearTween = seq;
        return seq;
    }

    public void KillAppear()
    {
        _appearTween?.Kill();
        _appearTween = null;
    }

    private void RenderCardData(ICardModel card)
    {
        transform.localScale = Vector3.one;

        if (_image)
            _image.sprite = card.Config.Icon;
        if (_levelText)
            _levelText.text = $"{TextLocalizator.LVL} {card.Level}";
        if (_description)
            _description.text = card.Description;
        if (_nameText)
            _nameText.text = card.Name;

        ApplyRarityGlow(card.Config.Rarity);
    }

    private void ApplyRarityGlow(Rarity rarity)
    {
        if (_glow == null || _rarityColors == null)
            return;

        if (!_rarityColors.TryGetValue(rarity, out var color))
            return;

        color.a = _glowAlpha;
        _glow.color = color;
    }

    private void RenderPrice(float price)
    {
        if (!_price)
            return;

        _price.Enable();
        _price.text = $"{(int)price}$";
        UpdatePriceColor();
    }

    private void RenderExp(float current, float max)
    {
        if (!_expSlider || !_expText)
            return;

        _expSlider.maxValue = max;
        _expSlider.value = current;
        _expText.text = $"{current}/{max}";
    }

    private void RenderAmount(int amount)
    {
        if (!_amountText)
            return;

        _amountText.Enable();
        _amountText.text = $"x{amount}";
    }

    private void RenderStats(ICardModel card)
    {
        if (!_statsParent)
            return;

        ResrtStats();

        foreach (var item in card.GetStatsText(card.IsOpen))
        {
            var holder = _poolService.Get(_statTextHolderPrefab, _statsParent);
            holder.RenderText(item, card.IsOpen);
            _statTextHolders.Add(holder);
        }
    }

    private void ResrtStats()
    {
        foreach (var holder in _statTextHolders)
        {
            if (holder != null && holder.gameObject.activeSelf)
                _poolService.Release(holder);
        }

        _statTextHolders.Clear();
    }

    private void MarkAsBought()
    {
        if (_buyButton)
            _buyButton.interactable = false;

        _buyedPanel?.Enable();
        _isPurchased = true;
    }

    private void OnClick()
    {
        if (_isPurchased)
            return;

        if (_offer != null)
            _equipmentAction?.Invoke(_offer, this);
        else if (_card != null)
            _artefactAction?.Invoke(_card, this);
    }

    private void UpdatePriceColor()
    {
        if (_price == null || _globalWallet == null)
            return;

        int price = GetCurrentPrice();
        if (price <= 0)
            return;

        _price.color = _globalWallet.Coins >= price ? Color.white : Color.red;
    }

    private int GetCurrentPrice()
    {
        if (_offer != null)
            return _offer.Price;
        if (_card != null)
            return (int)_card.Price;
        return 0;
    }
}