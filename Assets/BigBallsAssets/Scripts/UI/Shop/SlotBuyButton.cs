using BigBalls.Localization;
using BigBalls.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotBuyButton : ButtonClickHandler
{
    [Header("UI")]
    [SerializeField] private SlotCategory _slotCategory;
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private TMP_Text _stateText;
    [SerializeField] private GameObject _maxBadge;
    [SerializeField] private GameObject _lockedOverlay;

    private ISlotService _slotService;
    private GlobalWallet _wallet;

    public SlotCategory Category => _slotCategory;

    public void Bind (SlotCategory slotCategory, ISlotService slotService, GlobalWallet globalWallet)
    {
        Unbind();

        _slotCategory = slotCategory;
        _slotService = slotService;
        _wallet = globalWallet;

        if (_slotService != null)
            _slotService.SlotUnlocked += OnSlotUnlocked;

        if (_wallet != null)
            _wallet.Changed += OnWalletChanged;

        Refresh();
    }

    protected override void OnClick ()
    {
        base.OnClick();

        if (_slotService == null)
            return;

        if (_slotService.CanBuySlot(_slotCategory) == false)
            return;

        if (_slotService.TryBuySlot(_slotCategory) == false)
            return;

        Refresh();
    }

    private void OnSlotUnlocked (SlotCategory category)
    {
        if (category == _slotCategory)
            Refresh();
    }

    private void OnWalletChanged (float coins) => Refresh();


    public void Refresh ()
    {
        if (_slotService == null)
            return;

        bool canBuy = _slotService.CanBuySlot(_slotCategory);
        bool hasMoney = canBuy && _wallet != null && _wallet.Coins >= _slotService.GetSlotPrice(_slotCategory);

        if (_button != null)
            _button.interactable = hasMoney;

        if (_maxBadge != null)
            _maxBadge.SetActive(!canBuy);

        if (_lockedOverlay != null)
            _lockedOverlay.SetActive(!canBuy);

        if (_priceText != null)
            _priceText.text = canBuy ? $"{_slotService.GetSlotPrice(_slotCategory)}$" : "MAX";

        if (_stateText != null)
        {
            string nameText = _slotCategory == SlotCategory.Ball ? TextLocalizator.BallSlots : TextLocalizator.ArtefactSlots;

            _stateText.text = canBuy
               ? $"{nameText} {_slotService.GetUnlockedCount(_slotCategory)}/{_slotService.GetMaxCount(_slotCategory)}"
               : $"{TextLocalizator.AllSlotsOpen}";

            _priceText.color = hasMoney ? Color.yellow : Color.red;
        }
    }

    private void OnDestroy () => Unbind();

    private void Unbind ()
    {
        if (_slotService != null)
            _slotService.SlotUnlocked -= OnSlotUnlocked;

        if (_wallet != null)
            _wallet.Changed -= OnWalletChanged;
    }
}