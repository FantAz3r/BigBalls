using System;
using System.Collections.Generic;
using BigBalls.Services;
using BigBalls.StaticData;
using UnityEngine;

public class ShopService : IShopService
{
    private readonly ISaveService _save;
    private readonly GlobalWallet _wallet;
    private readonly ArtefactsRepository _artefacts;
    private readonly WeaponRepository _weapons;
    private readonly ArmorRepository _armors;
    private readonly HelmetRepository _helmets;
    private readonly GameConfig _config;

    public ShopService (ISaveService save, IResourceLoader loader, GlobalWallet wallet,
                       ArtefactsRepository artefacts, WeaponRepository weapons,
                       ArmorRepository armors, HelmetRepository helmets)
    {
        _save = save;
        _wallet = wallet;
        _artefacts = artefacts;
        _weapons = weapons;
        _armors = armors;
        _helmets = helmets;
        _config = loader.Load<GameConfig>();
    }

    public event Action<ICardModel> OfferPurchased;
    public event Action DailyRefreshed;

    private ShopSaveData Shop => _save.GameProgress.Shop;
    public IReadOnlyList<ICardModel> ArtefactOffers => new List<ICardModel>(_artefacts.AllModels.Values);

    public DateTime NextRefreshUtc
    {
        get
        {
            long ticks = _save.GameProgress.NextRefreshUtcTicks;
            if (ticks <= 0)
                return DateTime.MinValue;

            try
            {
                return new DateTime(ticks, DateTimeKind.Utc);
            }
            catch
            {
                return DateTime.MinValue;
            }
        }
    }

    public IReadOnlyList<ShopOffer> EquipmentCards
    {
        get
        {
            foreach (var offer in Shop.DailyEquipmentOffers)
            {
                if (offer.Card == null)
                    TryFindEquipment(offer.CardId, out offer.Card);

                offer.IsPurchased = Shop.DailyPurchasedSlots.Contains(offer.SlotIndex);
            }

            return Shop.DailyEquipmentOffers;
        }
    }

    public void RefreshDaily (bool force = false)
    {
        var now = DateTime.UtcNow;

        if (force == false && now < NextRefreshUtc)
            return;

        Shop.DailyEquipmentOffers.Clear();
        Shop.DailyPurchasedSlots.Clear();
        _save.GameProgress.NextRefreshUtcTicks = now.Date.AddDays(1).ToUniversalTime().Ticks;

        var allCards = new List<ICardModel>();
        var seenIds = new HashSet<int>();
        var seen = new HashSet<(Type, int)>();

        // Вспомогательная функция для добавления карты с проверками
        void TryAdd (ICardModel card)
        {
            if (card == null)
                return;

            if (!seenIds.Add(card.ID))
                return;

            if (!seen.Add((card.GetType(), card.ID)))
                return;

            if (IsMaxLevel(card))
                return;

            if (HasEnoughExpForMax(card))
                return;

            allCards.Add(card);
        }

        // Заполняем список карт
        foreach (var pair in _weapons.AllModels)
        {
            if (pair.Key == ItemType.Base)
                continue;

            TryAdd(pair.Value);
        }

        foreach (var pair in _armors.AllModels)
            TryAdd(pair.Value);

        foreach (var pair in _helmets.AllModels)
            TryAdd(pair.Value);

        int requiredCount = _config.DailyOfferPrices.Length;
        int slotIndex = 0;

        while (slotIndex < requiredCount && allCards.Count > 0)
        {
            int price = _config.DailyOfferPrices[slotIndex];

            ICardModel randomCard = null;
            int randomIndex = -1;

            for (int attempt = 0; attempt < allCards.Count; attempt++)
            {
                int idx = UnityEngine.Random.Range(0, allCards.Count);
                var candidate = allCards[idx];
                int candidatePrice = _config.UpgradePriceByRarity[candidate.Config.Rarity];

                if (candidatePrice <= price)
                {
                    randomCard = candidate;
                    randomIndex = idx;
                    break;
                }
            }

            if (randomCard == null)
            {
                slotIndex++;
                continue;
            }

            allCards.RemoveAt(randomIndex);

            int basePrice = _config.UpgradePriceByRarity[randomCard.Config.Rarity];
            int amount = Mathf.Max(1, price / basePrice);
            int finalPrice = amount * basePrice;

            Shop.DailyEquipmentOffers.Add(new ShopOffer
            {
                Card = randomCard,
                SlotIndex = slotIndex,
                Price = finalPrice,
                CardId = randomCard.ID,
                Rarity = randomCard.Config.Rarity,
                Amount = amount,
                XpReward = amount
            });

            slotIndex++;
        }

        _save.Save();
        DailyRefreshed?.Invoke();
    }

    public bool CanRefreshForAd () => Shop.DailyAdRefreshUsed < _config.MaxAdRefreshesPerDay;
    public int GetRemainingAdRefreshes () => Mathf.Max(0, _config.MaxAdRefreshesPerDay - Shop.DailyAdRefreshUsed);

    public bool TryRefreshForAd ()
    {
        if (CanRefreshForAd() == false)
            return false;

        Shop.DailyAdRefreshUsed++;
        RefreshDaily(force: true);
        return true;
    }

    public bool IsSlotPurchased (int slotIndex) => Shop.DailyPurchasedSlots.Contains(slotIndex);

    public bool TryBuyEquipment (ShopOffer offer)
    {
        if (offer == null || IsSlotPurchased(offer.SlotIndex))
            return false;

        if (_wallet.TrySpendCoins(offer.Price) == false)
            return false;

        offer.IsPurchased = true;
        Shop.DailyPurchasedSlots.Add(offer.SlotIndex);
        offer.Card.OpenItem();
        offer.Card.AddItemEXP(offer.Amount);
        _save.Save();

        if (TryFindEquipment(offer.CardId, out var model))
            OfferPurchased?.Invoke(model);

        return true;
    }

    public bool TryBuyArtefact (ICardModel card)
    {
        if (card == null)
            return false;

        if (card.IsOpen)
            return false;

        if (!_wallet.TrySpendCoins(card.Price))
            return false;

        card.OpenItem();
        _save.Save();
        OfferPurchased?.Invoke(card);
        return true;
    }

    public bool TryUpgradeArtefact (ICardModel card)
    {
        if (card == null || card.IsOpen == false)
            return false;

        if (_wallet.TrySpendCoins(card.Price) == false)
            return false;

        card.AddItemEXP(card.EXPForNextLevel);
        card.TryUpgradeNoneGameLevel();
        _save.Save();
        OfferPurchased?.Invoke(card);
        return true;
    }

    private bool TryFindEquipment (int id, out ICardModel model)
    {
        if (_weapons.AllModels.TryGetValue((ItemType) id, out var weapon))
        {
            model = weapon;
            return true;
        }

        if (_armors.AllModels.TryGetValue((ItemType) id, out var a))
        {
            model = a;
            return true;
        }

        if (_helmets.AllModels.TryGetValue((ItemType) id, out var h))
        {
            model = h;
            return true;
        }

        model = null;
        return false;
    }

    private bool IsMaxLevel (ICardModel card)
    {
        return card.NoneGameLevel >= card.MaxNoneGameLevel;
    }

    private bool HasEnoughExpForMax (ICardModel card)
    {
        if (card is ItemModel item)
        {
            if (item.NoneGameLevel >= item.MaxNoneGameLevel)
                return true;

            float totalExpNeeded = 0;
            int currentLevel = item.NoneGameLevel;
            int maxLevel = item.MaxNoneGameLevel;

            for (int lvl = currentLevel + 1; lvl <= maxLevel; lvl++)
            {
                totalExpNeeded += item.GetUpgradePrice(lvl);
            }

            return item.ItemEXP >= totalExpNeeded;
        }
        return false;
    }
}