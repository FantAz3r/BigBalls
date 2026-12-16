using System;
using BigBalls.Localization;
using TMPro;
using UnityEngine;
using VContainer;
public class Shop : PopupWindow
{
    [SerializeField] private EquipmentShopPanel _equipmentPanel;
    [SerializeField] private ArtefactShopPanel _artefactPanel;
    [SerializeField] private SlotShopPanel _slotPanel;
    [SerializeField] private BoosterShopPanel _boosterPanel;
    [SerializeField] private TMP_Text _refreshTimer;

    private IShopService _shop;

    private void OnDestroy ()
    {
        if (_shop != null)
        {
            _shop.OfferPurchased -= OnOfferPurchased;
            _shop.DailyRefreshed -= RefreshAll;
        }
    }

    private void Update ()
    {
        if (_refreshTimer == null && _shop == null)
            return;

        var span = _shop.NextRefreshUtc - DateTime.UtcNow;
        _refreshTimer.text = span.TotalSeconds > 0
            ? $"{TextLocalizator.UpdateIn}: {span.Hours:00}{TextLocalizator.Hour} {span.Minutes:00}{TextLocalizator.Minute}"
            : $"{TextLocalizator.UpdateIn}...";
    }

    [Inject]
    public void Construct (IShopService shop)
    {
        _shop = shop;
        _shop.OfferPurchased += OnOfferPurchased;
        _shop.DailyRefreshed += RefreshAll;
    }

    public override void Open ()
    {
        base.Open();
        _shop.RefreshDaily();
        RefreshAll();
    }

    private void RefreshAll ()
    {
        _equipmentPanel.Refresh();
        _artefactPanel.Refresh();
        _slotPanel.Refresh();
        _boosterPanel.Refresh();
    }

    private void OnOfferPurchased (ICardModel offer) => RefreshAll();
}