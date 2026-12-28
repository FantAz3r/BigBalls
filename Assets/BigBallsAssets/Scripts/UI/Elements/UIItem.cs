using System;
using System.Collections.Generic;
using BigBalls.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(HighliterUI))]
public class UIItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private RectTransform _selfRectTransform;
    [SerializeField] private int _sortingIndex;
    [SerializeField] private Image _upgradeArrow;
    [field: SerializeField] public CanvasGroup CanvasGroup { get; private set; }
    [field: SerializeField] public Image SlotImag { get; private set; }
    [field: SerializeField] public TMP_Text ItemLevelText { get; private set; }
    [field: SerializeField] public StatsButton StatsButton { get; private set; }

    private Transform _inventory;
    private Canvas _mainCanvas;
    private Transform _previousParent;
    private Slot _previousSlot;
    private bool _dropHandled;
    private Slot _hoveredSlot;

    private readonly List<RaycastResult> _raycastResults = new();

    public Slot SourceSlot { get; private set; }

    public void SetSourceSlot (Slot slot) => SourceSlot = slot;

    public event Action DragStarted;
    public event Action<UIItem> Clicked;
    public event Action DragEnded;
    public HighliterUI HighliterUI { get; private set; }
    public ICardModel Model { get; private set; }

    private void OnEnable ()
    {
        if (Model != null)
        {
            Model.Upgraded -= Render;
            Model.Changed -= Render;
            Model.Upgraded += Render;
            Model.Changed += Render;
            Render(Model);
        }
    }

    private void OnDisable ()
    {
        if (Model != null)
            Model.Upgraded -= Render;

        if (Model != null)
            Model.Changed -= Render;

        ClearHoveredSlot();
    }

    public void Init (Transform inventory, Canvas mainCanvas)
    {
        TryGetComponent(out HighliterUI highliter);

        HighliterUI = highliter;
        _inventory = inventory;
        _mainCanvas = mainCanvas;
    }

    public void Render (ICardModel card)
    {
        if (Model != null)
            Model.Upgraded -= Render;

        if (Model != null)
            Model.Changed -= Render;

        Model = card;
        Model.Upgraded += Render;
        Model.Changed += Render;

        _upgradeArrow.SetActive(Model.ItemEXP >= Model.EXPForNextLevel && Model.NoneGameLevel < Model.MaxNoneGameLevel);
        SlotImag.sprite = Model.Config.Icon;
        ItemLevelText.text = $"{TextLocalizator.LVL} {Model.NoneGameLevel}";
    }

    public void OnPointerClick (PointerEventData eventData)
    {
        Clicked?.Invoke(this);
        StatsButton.View();
    }

    public void OnDrag (PointerEventData eventData)
    {
        _selfRectTransform.anchoredPosition += eventData.delta / _mainCanvas.scaleFactor;

        UpdateHoveredSlot(eventData);
    }

    private void UpdateHoveredSlot (PointerEventData eventData)
    {
        Slot newSlot = FindSlotUnderPointer(eventData);

        if (newSlot == _hoveredSlot)
            return;

        ClearHoveredSlot();

        _hoveredSlot = newSlot;

        if (_hoveredSlot != null && _hoveredSlot != _previousSlot)
            _hoveredSlot.OnDragHoverEnter(this);
    }

    private Slot FindSlotUnderPointer (PointerEventData eventData)
    {
        _raycastResults.Clear();

        EventSystem.current.RaycastAll(eventData, _raycastResults);

        for (int i = 0; i < _raycastResults.Count; i++)
        {
            var slot = _raycastResults[i].gameObject.GetComponentInParent<Slot>();
            if (slot != null)
                return slot;
        }

        return null;
    }

    private void ClearHoveredSlot ()
    {
        if (_hoveredSlot != null)
        {
            _hoveredSlot.OnDragHoverExit(this);
            _hoveredSlot = null;
        }
    }

    public void OnBeginDrag (PointerEventData eventData)
    {
        StatsButton.View();

        _previousParent = transform.parent;
        _previousSlot = _previousParent.GetComponent<Slot>();
        SourceSlot = _previousSlot;
        _dropHandled = false;
        HighliterUI.Show(4);

        transform.SetParent(_inventory);
        transform.SetAsLastSibling();
        CanvasGroup.blocksRaycasts = false;

        Clicked?.Invoke(this);
        DragStarted?.Invoke();
    }

    public void OnEndDrag (PointerEventData eventData)
    {
        CanvasGroup.blocksRaycasts = true;

        ClearHoveredSlot();

        if (_dropHandled)
            return;

        if (_previousParent != null)
        {
            transform.SetParent(_previousParent);
            transform.localPosition = Vector3.zero;
            DragEnded?.Invoke();
        }
    }

    public void MarkDropHandled () => _dropHandled = true;
}