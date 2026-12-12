using System.Collections.Generic;
using System.Linq;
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


        foreach (var card in GetSortedOffers())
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

    private IEnumerable<ICardModel> GetSortedOffers ()
    {
        return _shop.ArtefactOffers
            .OrderBy(card => card.NoneGameLevel == card.MaxNoneGameLevel ? 1 : 0)
            .ThenBy(card => card.Config.Rarity)
            .ToList();
    }
}