using System;
using System.Collections.Generic;
using Assets.BigBallsAssets.Scripts.Services;
using AYellowpaper.SerializedCollections;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using BigBalls.Services;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private readonly List<StatTextHolder> _statTextHolders = new();
    private readonly List<StatsSlot> _statsSlots = new();

    [SerializeField] private Image _icon;
    [SerializeField] private Image _background;
    [SerializeField] private Image _descriptionPanel;

    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _descriptionText;

    [SerializeField] private Toggle _toggle;
    [SerializeField] private AddButton _advButton;

    [SerializeField] private RectTransform _statsParent;
    [SerializeField] private RectTransform _slotsParent;

    [SerializeField] private SoundStruct _appearSound;
    [SerializeField] private SerializedDictionary<Rarity, Color> _colorMap = new();
    [SerializeField] private Color _newCardTextColor = Color.white;
    [SerializeField] private Color _baseTextColor = Color.white;
    [SerializeField] private Color _goldBackgroundColor = Color.yellow;

    [SerializeField] private RectTransform _descriptionParent;
    [SerializeField] private Sprite _gold;

    private StatsSlot _slotPrefab;

    private IADVServise _advService;
    private IPoolService _poolService;
    private IWalletModel _wallet;
    private SoundSpawner _soundSpawner;
    private CardViewAnimator _animator;
    private StatTextHolder _statTextHolder;
    private PlayerCardHolder _playerCardHolder;

    private bool _isDisappearing;
    private bool _isSelected;

    public event Action Rewarded;
    public event Action<CardView> Selected;

    public AddButton AdvButton => _advButton;
    public ICardModel Model { get; private set; }

    private bool CanInteract => !_isDisappearing;

    private void OnEnable ()
    {
        transform.localScale = Vector3.one;
        _isDisappearing = false;
        _isSelected = false;
    }

    private void OnDestroy ()
    {
        _animator?.Clear(transform);
        ClearContent();
    }

    [Inject]
    public void Construct (
        IADVServise advService,
        IPoolService poolService,
        SoundSpawner soundSpawner,
        CardViewAnimator animator,
        IResourceLoader resourceLoader,
        IWalletModel walletModel)
    {
        _animator = animator;
        _advService = advService;
        _poolService = poolService;
        _soundSpawner = soundSpawner;
        _wallet = walletModel;
        _statTextHolder = resourceLoader.Load<StatTextHolder>();
        _slotPrefab = resourceLoader.Load<StatsSlot>();
    }

    public void Init (PlayerCardHolder playerCardHolder)
    {
        _playerCardHolder = playerCardHolder;
    }

    public void OnPointerClick (PointerEventData eventData)
    {
        if (_isDisappearing || _isSelected)
        {
            return;
        }

        _animator.PlayClickPop(transform);
        SelectCard();
        Selected?.Invoke(this);
    }

    public void OnPointerEnter (PointerEventData eventData)
    {
        if (!CanInteract)
        {
            return;
        }

        _animator.PlayHoverEnter(transform);
    }

    public void OnPointerExit (PointerEventData eventData)
    {
        if (!CanInteract)
        {
            return;
        }

        _animator.PlayHoverExit(transform);
    }

    public void LockCard ()
    {
        _isSelected = true;
    }

    public void Render (ICardModel card)
    {
        Model = card;

        RenderCommon(
            card,
            card.Name,
            card.HasPlayer ? $"{TextLocalizator.LVL}.{card.Level + 1}" : TextLocalizator.New);

        _toggle.isOn = card.HasPlayer == false;
        _descriptionPanel?.SetActive(card.HasPlayer == false);
        _toggle.Enable();
        _descriptionText.text = card.Description;
        SetupAdvButton(SelectCard);

        RenderStats(card);
    }

    public void RenderGold (int amount)
    {
        ClearContent();

        _icon.sprite = _gold;
        _nameText.text = $"{TextLocalizator.Gold}:{amount}$";
        _levelText.Disable();
        _toggle.Disable();
        _background.color = _goldBackgroundColor;
        _descriptionParent.Disable();

        SetupAdvButton(() => SelectGold(amount));
    }

    public void RenderEquipment (ICardModel card, int amount)
    {
        RenderCommon(
            card,
            $"{card.Name} X{amount}",
            card.IsOpen ? $"{TextLocalizator.LVL}.{card.Level}" : TextLocalizator.New);

        _toggle.Disable();
        _descriptionPanel.Disable();

        SetupAdvButton(() => SelectEquipment(card, amount));

        RenderStats(card);
    }

    public void PlayAppear (float delay = 0f)
    {
        _animator.PlayAppear(transform, delay, () => _soundSpawner.Spawn(_appearSound));
    }

    public void PlayDisappear (Action onComplete = null)
    {
        _isDisappearing = true;

        _animator.PlayDisappear(transform, () => onComplete?.Invoke());
    }

    private void RenderCommon (ICardModel card, string name, string levelText)
    {
        ClearContent();

        _background.color = _colorMap[card.Config.Rarity];
        _icon.sprite = card.Config.Icon;
        _nameText.text = name;
        _levelText.text = levelText;
        _descriptionParent.Enable();
        _levelText.Enable();
        _levelText.color = card.HasPlayer ? _baseTextColor : _newCardTextColor;

        _isSelected = false;
    }

    private void SetupAdvButton (Action action)
    {
        bool canShow = _advService.CanShowRewardADV(AdvId.CardReward);
        _advButton?.SetActive(canShow);

        if (canShow)
        {
            _advButton.SetRewardAction(action, AdvId.CardReward);
        }
    }

    private void FinishSelection ()
    {
        Rewarded?.Invoke();
        transform.Disable();
    }

    private void SelectGold (int amount)
    {
        if (amount > 0)
            _wallet.AddCoins(amount);

        FinishSelection();
    }

    private void SelectEquipment (ICardModel card, int amount)
    {
        if (card == null)
            return;

        card.OpenItem();
        card.AddItemEXP(amount);
        FinishSelection();
    }

    private void SelectCard ()
    {
        if (Model.HasPlayer == false)
        {
            _playerCardHolder.Add(Model);

            if (Model is BallModel)
            {
                Model.OpenItem();
            }

            Model.AddToPlayer();
        }
        else
        {
            Model.Upgrade();
        }

        FinishSelection();
    }

    private void RenderStats (ICardModel card)
    {
        switch (card)
        {
            case WeaponModel weaponModel:

                _slotsParent.Enable();

                foreach (var item in weaponModel.UniqueBallModels())
                    AddSlot(item, weaponModel, unlocked: true, unlockLevel: 0);

                foreach (var (item, lvl) in weaponModel.NextBallModels())
                    AddSlot(item, weaponModel, unlocked: false, unlockLevel: lvl);

                break;

            case HelmetModel helmetModel:

                _slotsParent.Enable();

                foreach (var item in helmetModel.GetArtefacts())
                    AddSlot(item, helmetModel, unlocked: true, unlockLevel: helmetModel.Level);

                break;

            default:
                _statsParent.Enable();

                foreach (ItemStat item in card.GetStatsText(true))
                {
                    StatTextHolder holder = _poolService.Get(_statTextHolder, _statsParent);
                    holder.RenderText(item, true);
                    _statTextHolders.Add(holder);
                }

                break;
        }
    }

    private void AddSlot (ICardModel card, ICardModel owner, bool unlocked, int unlockLevel)
    {
        StatsSlot slot = _poolService.Get(_slotPrefab, _slotsParent);
        slot.RenderSlots(card, owner, unlocked, unlockLevel);
        _statsSlots.Add(slot);
    }

    private void ClearContent ()
    {
        ReleaseList(_statTextHolders);
        ReleaseList(_statsSlots);
    }

    private void ReleaseList<T> (List<T> items) where T : Component
    {
        foreach (T item in items)
        {
            if (item != null)
                _poolService.Release(item);
        }

        items.Clear();
    }
}