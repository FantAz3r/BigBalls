using System.Collections.Generic;
using System.Linq;
using BigBalls.Services;
using BigBalls.StaticData;
using UnityEngine;

public class ChestCalculator
{
    private const int MinCardSameRarity = 1;
    private const int MaxCardSameRarity = 2;

    private readonly ArmorRepository _armorRepository;
    private readonly WeaponRepository _weaponRepository;
    private readonly HelmetRepository _helmetRepository;
    private readonly GameConfig _gameConfig;
    private readonly List<ICardModel> _cards = new();
    public ChestModel ChestModel { get; private set; }

    public ChestCalculator (ArmorRepository armorRepository, WeaponRepository weaponRepository, HelmetRepository helmetRepository, IResourceLoader resourceLoader)
    {
        _armorRepository = armorRepository;
        _weaponRepository = weaponRepository;
        _helmetRepository = helmetRepository;

        _cards.AddRange(_weaponRepository.AllModels.Values);
        _cards.Remove(_weaponRepository.AllModels[ItemType.Base]);
        _cards.AddRange(_armorRepository.AllModels.Values);
        _cards.AddRange(_helmetRepository.AllModels.Values);
        _gameConfig = resourceLoader.Load<GameConfig>();
    }

    public ChestOpenResult OpenChest (ChestModel model)
    {
        ChestModel = model;
        var result = new ChestOpenResult();
        int totalCards = model.GetCardCount();
        var availableCards = _cards;
        result.GoldAmount += model.Config.GetGold();

        if (availableCards.Count == 0)
        {
            result.GoldAmount += CalculateGoldCompensation(totalCards);
            return result;
        }

        var cardsByRarity = GroupCardsByRarity(availableCards);
        var generatedRarities = GenerateCardRarities(model, totalCards);
        var groupedRarities = generatedRarities
            .GroupBy(r => r)
            .ToDictionary(g => g.Key, g => g.Count());

        foreach (var kvp in groupedRarities)
        {
            ProcessRarityGroup(result, model, kvp.Key, kvp.Value, cardsByRarity);
        }

        result.Cards = result.Cards
           .GroupBy(card => card)
           .OrderBy(group => group.Key.Config.Rarity)
           .ThenByDescending(group => group.Count())
           .SelectMany(group => group)
           .ToList();

        return result;
    }

    private List<Rarity> GenerateCardRarities (ChestModel model, int totalCards)
    {
        var result = new List<Rarity>(totalCards);

        var chances = new Dictionary<Rarity, float>();
        float totalChance = 0f;

        foreach (Rarity rarity in model.Config.RarityChance.Keys)
        {
            float chance = model.GetRarityChance(rarity);

            if (chance > 0f)
            {
                chances[rarity] = chance;
                totalChance += chance;
            }
        }

        if (totalChance <= 0f) return result;


        for (int i = 0; i < totalCards; i++)
        {
            float roll = Random.Range(0f, totalChance);
            float cumulative = 0f;

            foreach (var kvp in chances)
            {
                cumulative += kvp.Value;

                if (roll <= cumulative)
                {
                    result.Add(kvp.Key);
                    break;
                }
            }
        }

        return result;
    }

    private void ProcessRarityGroup (ChestOpenResult result, ChestModel model, Rarity rarity, int copiesToGive, Dictionary<Rarity, List<ICardModel>> cardsByRarity)
    {
        if (!cardsByRarity.TryGetValue(rarity, out var candidates) || candidates.Count == 0)
        {
            result.GoldAmount += CalculateRarityGoldCompensation(rarity, copiesToGive);
            return;
        }

        var notMaxed = candidates
            .Where(c => c.Level < c.MaxLevel)
            .ToList();

        if (notMaxed.Count == 0)
        {
            result.GoldAmount += CalculateRarityGoldCompensation(rarity, copiesToGive);
            return;
        }

        int maxTypes = GetMaxTypesForRarity(rarity, model.Config.Rarity);
        int typesToUse = Mathf.Min(maxTypes, notMaxed.Count);
        var chosenTypes = PickRandomTypes(notMaxed, typesToUse);
        DistributeCopiesToTypes(result, rarity, copiesToGive, chosenTypes);
    }

    private void DistributeCopiesToTypes (ChestOpenResult result, Rarity rarity, int totalCopies, List<ItemModel> types)
    {
        if (types.Count == 0)
            return;

        int baseCopies = totalCopies / types.Count;
        int remainder = totalCopies % types.Count;

        for (int i = 0; i < types.Count; i++)
        {
            int copiesForThisType = baseCopies + (i < remainder ? 1 : 0);
            int actuallyGiven = GiveCopiesToType(result, types[i], copiesForThisType);

            if (actuallyGiven < copiesForThisType)
            {
                result.GoldAmount += CalculateRarityGoldCompensation(rarity, copiesForThisType - actuallyGiven);
            }
        }
    }

    private Dictionary<Rarity, List<ICardModel>> GroupCardsByRarity (List<ICardModel> cards)
    {
        return cards.GroupBy(card => card.Config.Rarity).ToDictionary(g => g.Key, g => g.ToList());
    }

    private int GetMaxTypesForRarity (Rarity rarity, Rarity chestRarity)
    {
        return rarity <= chestRarity ? Random.Range(MinCardSameRarity, MaxCardSameRarity + 1) : 1;
    }

    private List<ItemModel> PickRandomTypes (List<ICardModel> source, int count)
    {
        return source
            .OrderBy(_ => Random.value)
            .Take(count)
            .OfType<ItemModel>()
            .ToList();
    }

    private int GiveCopiesToType (ChestOpenResult result, ItemModel card, int copies)
    {
        int given = 0;

        for (int c = 0; c < copies; c++)
        {
            if (card.Level >= card.MaxLevel) break;
            if (!card.IsOpen) card.OpenItem();

            result.Cards.Add(card);
            given++;
        }
        return given;
    }

    private int CalculateRarityGoldCompensation (Rarity rarity, int count)
    {
        _gameConfig.UpgradePriceByRarity.TryGetValue(rarity, out int price);
        return price * count;
    }

    private int CalculateGoldCompensation (int totalCards)
    {
        _gameConfig.UpgradePriceByRarity.TryGetValue(Rarity.Common, out int price);
        return price * totalCards;
    }
}