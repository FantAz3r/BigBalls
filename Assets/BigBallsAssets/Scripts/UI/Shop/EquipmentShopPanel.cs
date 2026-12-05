using System.Collections.Generic;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class EquipmentShopPanel : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private ShopCard _prefab;

    private IShopService _shop;
    private IPoolService _poolService;
    private readonly List<ShopCard> _views = new();

    [Inject]
    public void Construct (IShopService shop, IPoolService poolService)
    {
        _shop = shop;
        _poolService = poolService;
    }

    public void Refresh ()
    {
        foreach (var card in _views)
        {
            card.ResetState();
            _poolService.Release(card);
        }

        _views.Clear();

        foreach (var offer in _shop.EquipmentCards)
        {
            var cardView = _poolService.Get(_prefab, _container);
            cardView.Render(offer, OnBuy);
            _views.Add(cardView);
        }
    }

    private void OnBuy (ShopOffer offer, ShopCard cardView)
    {
        Debug.Log("OnBuy");

        if (_shop.TryBuyEquipment(offer))
        {
            cardView.OnPurchaseComplete(offer.Card);
        }
    }
}