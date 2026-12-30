using System;
using BigBalls.Providers;
using BigBalls.Services;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

[RequireComponent(typeof(HighliterUI))]
public class Slot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Image _image;
    [SerializeField] private Sprite _lockImage;
    [SerializeField] private Image _highlite;

    [SerializeField] private Image _background;

    [SerializeField] private TMP_Text _text;

    [SerializeField] private Image _slotImage;

    [SerializeField] private Image _weaponTip;
    [SerializeField] private Image _armorTip;
    [SerializeField] private Image _helmetTip;

    [SerializeField] private CardType _slotType;
    [field: SerializeField] public bool IsActiveSlot { get; private set; }
    [field: SerializeField] public HighliterUI HighliterUI { get; private set; }

    private IItemConainerProvider _itemContainer;
    private GameConfig _gameConfig;

    public event Action Droped;
    public ICardModel Card { get; private set; }
    public Image CurrentImage { get; private set; }
    public UIItem CurrentItem { get; private set; }
    public CardType SlotType => _slotType;

    [Inject]
    public void Construct (IItemConainerProvider itemConainerProvider, IResourceLoader resourceLoader)
    {
        _itemContainer = itemConainerProvider;
        _gameConfig = resourceLoader.Load<GameConfig>();
    }

    public void Init (CardType slotType, bool isActiveSlot)
    {
        _slotType = slotType;
        IsActiveSlot = isActiveSlot;
        HighliterUI = GetComponent<HighliterUI>();

        ApplyRarityColor(Rarity.None);

        _highlite.Disable();
        ShowTip(true);
        SetHighlite(false);
    }

    public void View (ICardModel card = null, bool locked = false)
    {
        Card = card;

        _image.SetActive(card != null || locked);
        _image.sprite = card == null ? _lockImage : card.Config.Icon;
        _text.text = card == null ? string.Empty : card.Level.ToString();

        ApplyRarityColor(card != null ? card.Config.Rarity : Rarity.None);
    }

    public void View (Sprite card, string text = default, bool locked = false)
    {
        _image.SetActive(card != null || locked);
        _image.sprite = card;
        _text.text = text;
    }

    public void Clear ()
    {
        Card = null;
        gameObject?.SetActive(false);
    }

    public bool CanAccept (UIItem item)
    {
        if (item == null || item.Model == null)
            return false;

        if (_slotType == CardType.None)
            return false;

        if (CurrentItem == item)
            return false;

        if (_slotType != CardType.Any && item.Model.Config.Type != _slotType)
            return false;

        if (CurrentItem == null)
            return true;

        var sourceSlot = item.SourceSlot;

        if (sourceSlot == null || sourceSlot == this)
            return false;

        if (sourceSlot.SlotType != CardType.Any
            && sourceSlot.SlotType != CardType.None
            && CurrentItem.Model.Config.Type != sourceSlot.SlotType)
            return false;

        return true;
    }

    public void OnDragHoverEnter (UIItem item)
    {
        if (!CanAccept(item))
            return;

        SetHighlite(true);
    }

    public void OnDragHoverExit (UIItem item)
    {
        SetHighlite(false);
    }

    private void SetHighlite (bool isShow)
    {
        _highlite?.SetActive(isShow);
    }

    public void OnDrop (PointerEventData eventData)
    {
        var draggedItem = eventData.pointerDrag.GetComponent<UIItem>();

        if (draggedItem == null)
            return;

        if (_slotType == CardType.None)
            return;

        if (_slotType != CardType.Any && draggedItem.Model.Config.Type != _slotType)
            return;

        if (CurrentItem == draggedItem)
            return;

        if (CurrentItem != null)
        {
            var otherItem = CurrentItem;
            var sourceSlot = draggedItem.SourceSlot;

            if (sourceSlot == null || sourceSlot == this)
                return;

            if (sourceSlot.SlotType != CardType.Any
                && sourceSlot.SlotType != CardType.None
                && otherItem.Model.Config.Type != sourceSlot.SlotType)
                return;

            sourceSlot.RemoveItem(draggedItem);
            RemoveItem(otherItem);
            PlaceItem(draggedItem);
            sourceSlot.PlaceItem(otherItem);

            draggedItem.MarkDropHandled();
            otherItem.MarkDropHandled();

            SetHighlite(false);
            return;
        }

        PlaceItem(draggedItem);
        draggedItem.MarkDropHandled();
        draggedItem.StatsButton.View();

        SetHighlite(false);
    }

    public void PlaceItem (UIItem item)
    {
        if (CurrentItem == item)
            return;

        var oldSlot = item.SourceSlot;
        if (oldSlot != null && oldSlot != this)
            oldSlot.RemoveItem(item);

        SetItem(item);
        ApplyRarityColor(item.Model.Config.Rarity);
        item.transform.SetParent(transform);
        item.transform.localPosition = Vector3.zero;
        item.SetSourceSlot(this);

        if (IsActiveSlot)
            _itemContainer.Add(item.Model);
    }

    public void RemoveItem (UIItem item)
    {
        if (IsActiveSlot)
            _itemContainer.Remove(item.Model);

        ApplyRarityColor(Rarity.None);
        item.SetSourceSlot(null);
        SetItem(null);
        ShowTip(true);
    }

    public void SetItem (UIItem item)
    {
        CurrentItem = item;

        if (item)
        {
            Droped?.Invoke();
            ApplyRarityColor(CurrentItem.Model.Config.Rarity);
        }

        ShowTip(false);
    }

    private void ApplyRarityColor (Rarity rarity)
    {
        if (_slotImage != null)
            _slotImage.color = _gameConfig.Colors[rarity];
    }

    private void ShowTip (bool isShow)
    {
        if (_slotType == CardType.Weapon)
            _weaponTip.enabled = isShow;
        else if (_slotType == CardType.Armor)
            _armorTip.enabled = isShow;
        else if (_slotType == CardType.Helmet)
            _helmetTip.enabled = isShow;
    }
}