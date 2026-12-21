using System;
using System.Collections.Generic;
using System.Linq;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class PlayerSlots : MonoBehaviour
{
    [SerializeField] private List<Slot> _ballSlots = new();
    [SerializeField] private List<Slot> _artefactSlots = new();

    [SerializeField] private RectTransform _ballPanel;
    [SerializeField] private RectTransform _artefactPanel;

    public Action OnBallsWindowRequested;
    public Action OnArtefactsWindowRequested;

    private PlayerCardHolder _cardHolder;
    private ISlotService _slotService;
    private IPoolService _poolService;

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

    [Inject]
    public void Construct (ISlotService slotService, IPoolService poolService)
    {
        _slotService = slotService;
        _poolService = poolService;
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

        RefreshSlots(_ballSlots, _ballPanel, _cardHolder.Balls, SlotCategory.Ball, OnBallsWindowRequested);
        RefreshSlots(_artefactSlots, _artefactPanel, _cardHolder.Artefacts, SlotCategory.Artefact, OnArtefactsWindowRequested);
    }

    private void RefreshSlots<T> (
        List<Slot> slots,
        RectTransform panel,
        IEnumerable<T> items,
        SlotCategory category,
        Action onWindowRequested) where T : ICardModel
    {
        var list = items.ToList();
        int max = _slotService.GetUnlockedCount(category);

        if (panel != null)
            panel.SetActive(list.Count > 0);

        if (list.Count > 0)
        {
            onWindowRequested?.Invoke();
        }

        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];

            if (slot == null)
                continue;

            bool isUnlocked = i < max;
            bool hasItem = isUnlocked && i < list.Count;

            slot.SetActive(true);

            if (isUnlocked == false)
            {
                slot.View(locked: true);
                continue;
            }

            if (hasItem)
            {
                slot.View(list[i]);
            }
            else
            {
                slot.View();
            }
        }
    }
}