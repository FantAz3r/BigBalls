using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class InventoryTutorial : MonoBehaviour
{
    [SerializeField] private List<HighliterUI> _highliterUIs = new();

    [SerializeField] private TutorialPanel _tutorialPanel;
    [SerializeField] private TextViewer _textViewer;
    [SerializeField] private HighliterUI _exitButton;
    [SerializeField] private HighliterUI _ugradebutton;
    [SerializeField] private Slot _weaponSlot;
    [SerializeField] private RectTransform _inventoryPanel;
    [SerializeField] private RectTransform _equipPanel;
    [SerializeField] private RectTransform _upgradePanel;

    [SerializeField] private CardInventory _inventory;
    [SerializeField] private ClickHand _clickHand;
    [SerializeField] private RectTransform _canvasRect;

    private Slot _highlitedSlot;
    private ISaveService _saveService;

    [Inject]
    public void Construct (ISaveService saveService)
    {
        _saveService = saveService;
    }

    private void OnEnable ()
    {
        if (_saveService == null)
            return;
        _inventory.Inited += WriteStartText;
    }

    private void OnDisable ()
    {
        _inventory.Inited -= WriteStartText;
        _tutorialPanel.Clicked -= ClickCardPanel;
    }

    public void WriteStartText ()
    {
        _inventory.Inited -= WriteStartText;

        if (_saveService.GameProgress.InventoryTutotialComplite)
        {
            CloseTutorial();
            _clickHand.Disable();
            return;
        }

        _tutorialPanel.Clicked += ClickCardPanel;
        _textViewer.WriteNext();
    }

    public void ClickCardPanel ()
    {
        _tutorialPanel.Clicked -= ClickCardPanel;
        _textViewer.WriteNext();

        if (_inventory.Slots.Count > 0)
        {
            foreach (var slot in _inventory.Slots)
            {
                if (slot.CurrentItem != null)
                {
                    _clickHand.PlayClick((RectTransform) slot.transform, _canvasRect);
                    _highlitedSlot = slot;
                    slot.HighliterUI.Show();
                    slot.CurrentItem?.HighliterUI.Show(4);
                }
            }
        }

        foreach (var slot in _inventory.Slots)
        {
            if (slot.CurrentItem != null)
                slot.CurrentItem.Clicked += ShowDrag;
        }
    }

    public void ShowDrag (UIItem iItem)
    {
        _textViewer.WriteNext();

        foreach (var slot in _inventory.Slots)
        {
            if (slot.CurrentItem != null)
                slot.CurrentItem.Clicked -= ShowDrag;
        }

        _weaponSlot.HighliterUI.Show();
        _weaponSlot.CurrentItem?.HighliterUI.Show(4);


        _weaponSlot.Droped += ClickUpgrade;

        _clickHand.PlayDragItem(
            iItem,
            (RectTransform) iItem.SourceSlot.transform,
            _weaponSlot);
    }

    public void ClickUpgrade ()
    {
        _textViewer.WriteNext();

        _highlitedSlot.HighliterUI.Hide();
        _highlitedSlot.CurrentItem?.HighliterUI.Hide();

        _weaponSlot.HighliterUI.Hide();
        _weaponSlot.CurrentItem?.HighliterUI.Hide();

        _weaponSlot.Droped -= ClickUpgrade;
        _ugradebutton.Show();

        _clickHand.PlayClick((RectTransform) _ugradebutton.transform, _canvasRect);

        _weaponSlot.CurrentItem.Model.AddItemEXP(_weaponSlot.CurrentItem.Model.EXPForNextLevel);
        _weaponSlot.CurrentItem.Render(_weaponSlot.CurrentItem.Model);

        var upgradeButton = _ugradebutton.GetComponent<ItemUpgradeButton>();
        upgradeButton.Clicked += Exit;
    }

    public void Exit ()
    {
        _textViewer.WriteNext();

        var upgradeButton = _ugradebutton.GetComponent<ItemUpgradeButton>();
        upgradeButton.Clicked -= Exit;
        _ugradebutton.Hide();

        _exitButton.Show(2);

        _clickHand.PlayClick((RectTransform) _exitButton.transform, _canvasRect);

        _saveService.GameProgress.InventoryTutotialComplite = true;
        _saveService.Save();
    }

    public void CloseTutorial ()
    {
        foreach (var item in _highliterUIs)
        {
            item.Show(1);

            if (item.gameObject.TryGetComponent(out Slot slot))
                slot.CurrentItem?.HighliterUI.EnableRaycast();
        }

        foreach (var item in _inventory.Slots)
        {
            item.HighliterUI.Show(1);
            item.CurrentItem?.HighliterUI.EnableRaycast();
        }

        _tutorialPanel.Disable();
    }
}