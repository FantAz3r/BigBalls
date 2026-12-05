using System.Collections.Generic;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class ArtefactShopPanel : MonoBehaviour
{
    [SerializeField] private Transform _content;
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
            _poolService.Release(card);
        _views.Clear();

        foreach (var card in _shop.ArtefactOffers)
        {
            var cardView = _poolService.Get(_prefab, _content);
            cardView.Render(card, (card, cardView) => OnBuy(card, cardView));
            _views.Add(cardView);
        }

        void OnBuy (ICardModel card, ShopCard cardView)
        {
            bool success = card.IsOpen
                ? _shop.TryUpgradeArtefact(card)
                : _shop.TryBuyArtefact(card);

            if (success)
                cardView.OnPurchaseComplete(card);
        }
    }
}