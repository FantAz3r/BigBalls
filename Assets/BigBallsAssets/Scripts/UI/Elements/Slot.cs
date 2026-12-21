using System;
using AYellowpaper.SerializedCollections;
using BigBalls.Providers;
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
    [SerializeField] private SerializedDictionary<Rarity, Sprite> _sprites = new SerializedDictionary<Rarity, Sprite>();

    [SerializeField] private Image _weaponTip;
    [SerializeField] private Image _armorTip;
    [SerializeField] private Image _helmetTip;

    [SerializeField] private CardType _slotType;
    [field: SerializeField] public bool IsActiveSlot { get; private set; }
    [field: SerializeField] public HighliterUI HighliterUI { get; private set; }

    private IItemConainerProvider _itemContainer;

    public event Action Droped;
    public ICardModel Card { get; private set; }
    public Image CurrentImage { get; private set; }
    public UIItem CurrentItem { get; private set; }
    public CardType SlotType => _slotType;

    [Inject]
    public void Construct (IItemConainerProvider itemConainerProvider)
    {
        _itemContainer = itemConainerProvider;
    }

    public void Init (CardType slotType, bool isActiveSlot)
    {
        _slotType = slotType;
        IsActiveSlot = isActiveSlot;
        HighliterUI = GetComponent<HighliterUI>();
        _slotImage.sprite = _sprites[Rarity.None];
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

        if (card != null)
            _background.sprite = _sprites[card.Config.Rarity];
        else
            _background.sprite = _sprites[Rarity.None];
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

        _slotImage.sprite = _sprites[Rarity.None];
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
            _slotImage.sprite = _sprites[CurrentItem.Model.Config.Rarity];
        }

        ShowTip(false);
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