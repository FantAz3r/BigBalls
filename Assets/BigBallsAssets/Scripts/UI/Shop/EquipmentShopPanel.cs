using System.Collections.Generic;
using BigBalls.Services;
using DG.Tweening;
using UnityEngine;
using VContainer;

public class EquipmentShopPanel : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private ShopCard _prefab;

    [Header("Appear Animation")]
    [SerializeField] private float _cardAppearDelay = 0.08f;

    private IShopService _shop;
    private IPoolService _poolService;
    private readonly List<ShopCard> _views = new();
    private Sequence _appearSequence;

    private void OnDisable()
    {
        _appearSequence?.Kill();
        _appearSequence = null;

        foreach (var card in _views)
            card.KillAppear();
    }

    [Inject]
    public void Construct(IShopService shop, IPoolService poolService)
    {
        _shop = shop;
        _poolService = poolService;
    }

    public void Refresh()
    {
        ClearViews();

        int index = 0;
        foreach (var offer in _shop.EquipmentCards)
        {
            var cardView = _poolService.Get(_prefab, _container);
            cardView.Render(offer, OnBuy);
            _views.Add(cardView);

            float delay = index * _cardAppearDelay;
            cardView.PlayAppear(delay);

            index++;
        }
    }

    private void ClearViews()
    {
        _appearSequence?.Kill();
        _appearSequence = null;

        foreach (var card in _views)
        {
            card.KillAppear();
            card.ResetState();
            _poolService.Release(card);
        }

        _views.Clear();
    }

    private void OnBuy(ShopOffer offer, ShopCard cardView)
    {
        if (_shop.TryBuyEquipment(offer))
            cardView.OnPurchaseComplete(offer.Card);
    }
}