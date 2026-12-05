using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;

public class PlayerSlots : MonoBehaviour
{
    [SerializeField] private List<Slot> _ballSlots = new();
    [SerializeField] private List<Slot> _artefactSlots = new();

    [SerializeField] private RectTransform _ballPanel;
    [SerializeField] private RectTransform _artefactPanel;

    private PlayerCardHolder _cardHolder;
    private ISlotService _slotService;

    [Inject]
    public void Construct (ISlotService slotService)
    {
        _slotService = slotService;
    }

    private void OnDestroy ()
    {
        if (_cardHolder != null)
        {
            _cardHolder.CardAdded -= OnCardChanged;
            _cardHolder.CardRemoved -= OnCardChanged;
            _cardHolder.CardChanged -= OnCardChanged;
        }

        if (_slotService != null)
            _slotService.SlotUnlocked -= OnSlotUnlocked;
    }

    public void Init (PlayerCardHolder holder)
    {
        if (_cardHolder != null)
        {
            _cardHolder.CardAdded -= OnCardChanged;
            _cardHolder.CardRemoved -= OnCardChanged;
            _cardHolder.CardChanged -= OnCardChanged;
        }

        if (_slotService != null)
            _slotService.SlotUnlocked -= OnSlotUnlocked;

        _cardHolder = holder;
        _cardHolder.CardAdded += OnCardChanged;
        _cardHolder.CardRemoved += OnCardChanged;
        _cardHolder.CardChanged += OnCardChanged;
        _slotService.SlotUnlocked += OnSlotUnlocked;

        Refresh();
    }

    private void OnCardChanged (ICardModel card) => Refresh();
    private void OnSlotUnlocked (SlotCategory category) => Refresh();

    private void Refresh ()
    {
        if (_cardHolder == null)
            return;

        RefreshSlots(_ballSlots, _ballPanel, _cardHolder.Balls, SlotCategory.Ball);
        RefreshSlots(_artefactSlots, _artefactPanel, _cardHolder.Artefacts, SlotCategory.Artefact);
    }

    private void RefreshSlots<T> (
        List<Slot> slots,
        RectTransform panel,
        IEnumerable<T> items,
        SlotCategory category) where T : ICardModel
    {
        var list = items.ToList();
        int max = _slotService.GetUnlockedCount(category);

        if (panel != null)
            panel.gameObject.SetActive(max > 0);

        for (int i = 0; i < slots.Count; i++)
        {
            bool active = i < max;

            slots[i].SetActive(active);

            if (active && i < list.Count)
            {
                slots[i].Enable();
                slots[i].View(list[i]);
            }
            else
            {
                slots[i].Disable();
                slots[i].Clear();
            }
        }
    }
}