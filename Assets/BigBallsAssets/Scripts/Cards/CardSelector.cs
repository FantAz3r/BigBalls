using System;
using System.Collections.Generic;
using System.Linq;
using Assets.BigBallsAssets.Scripts.ScriptableObject.Datas;
using BigBalls.Services;
using BigBalls.StaticData;
using Random = UnityEngine.Random;

public class CardSelector
{
    private readonly CardSelectorSettings _settings;
    private readonly BallRepository _ballsRepository;
    private readonly ArtefactsRepository _artefactsRepository;
    private readonly ArmorRepository _armorRepository;
    private readonly WeaponRepository _weaponRepository;
    private readonly HelmetRepository _helmetRepository;
    private readonly GameConfig _gameConfig;

    private PlayerCardHolder _playerCardHolder;
    private List<ICardModel> _currentCards = new();
    private List<CardSelectionEntry> _currentEntries = new();
    private HashSet<ICardModel> _lastShownCards = new();

    public int AvailableCount { get; private set; }

    public CardSelector (
        BallRepository ballsRepository,
        ArtefactsRepository artefactsRepository,
        ArmorRepository armorRepository,
        WeaponRepository weaponRepository,
        HelmetRepository helmetRepository,
        IResourceLoader resourceLoader)
    {
        _ballsRepository = ballsRepository;
        _artefactsRepository = artefactsRepository;
        _armorRepository = armorRepository;
        _weaponRepository = weaponRepository;
        _helmetRepository = helmetRepository;
        _gameConfig = resourceLoader.Load<GameConfig>();
        _settings = _gameConfig.CardSelectorSettings;
    }

    public void Init (PlayerCardHolder playerCardHolder)
    {
        _playerCardHolder = playerCardHolder;
    }

    public IEnumerable<ICardModel> GetCardsForSelection ()
    {
        if (_currentEntries == null || _currentEntries.Count == 0)
        {
            GetSelectionForMenu();
        }

        return _currentCards;
    }

    public List<CardSelectionEntry> GetSelectionForMenu ()
    {
        if (HasCachedEntries())
        {
            return _currentEntries;
        }

        List<ICardModel> availableCards = GetAvailableModels();
        AvailableCount = availableCards.Count;

        if (availableCards.Count == 0)
        {
            return SetCurrentEntries(BuildFallbackSelection());
        }

        List<ICardModel> pool = FilterUnshownWithFallback(availableCards);

        int countToSelect = Math.Min(_settings.CardsPerSelect, pool.Count);
        List<ICardModel> chosen = SelectCardsByRarityChance(Shuffle(pool), countToSelect);

        return SetCurrentEntries(chosen.Select(CardSelectionEntry.Regular).ToList(), chosen);
    }

    public List<CardSelectionEntry> GetSelectionForReroll ()
    {
        List<ICardModel> availableCards = GetAvailableModels();
        AvailableCount = availableCards.Count;

        if (availableCards.Count == 0)
        {
            return SetCurrentEntries(BuildFallbackSelection());
        }

        if (AvailableCount <= _settings.CardsPerSelect)
        {
            if (HasCachedEntries())
            {
                return _currentEntries;
            }

            List<ICardModel> chosenSmall = SelectCardsByRarityChance(
                Shuffle(availableCards),
                Math.Min(_settings.CardsPerSelect, availableCards.Count));

            return SetCurrentEntries(chosenSmall.Select(CardSelectionEntry.Regular).ToList(), chosenSmall);
        }

        List<ICardModel> pool = availableCards.Count < _settings.CardsPerSelect * 2
            ? availableCards
            : FilterUnshownWithFallback(availableCards);

        int countToSelect = Math.Min(_settings.CardsPerSelect, pool.Count);
        List<ICardModel> chosen = SelectCardsByRarityChance(Shuffle(pool), countToSelect);

        return SetCurrentEntries(chosen.Select(CardSelectionEntry.Regular).ToList(), chosen);
    }

    public void SaveCurrentCards (List<ICardModel> cardModels)
    {
        _currentCards = cardModels ?? new List<ICardModel>();
        _currentEntries = _currentCards.Select(CardSelectionEntry.Regular).ToList();
    }

    private bool HasCachedEntries ()
    {
        return _currentEntries != null && _currentEntries.Count > 0;
    }

    private List<CardSelectionEntry> SetCurrentEntries (List<CardSelectionEntry> entries, List<ICardModel> chosen = null)
    {
        _currentEntries = entries;

        _currentCards = entries
            .Where(e => e.Model != null)
            .Select(e => e.Model)
            .ToList();

        if (chosen != null)
        {
            _lastShownCards = new HashSet<ICardModel>(chosen);
        }

        return _currentEntries;
    }

    private List<ICardModel> FilterUnshownWithFallback (List<ICardModel> availableCards)
    {
        List<ICardModel> filtered = availableCards
            .Where(card => !_lastShownCards.Contains(card))
            .ToList();

        if (filtered.Count < _settings.CardsPerSelect)
        {
            filtered.AddRange(availableCards.Where(card => _lastShownCards.Contains(card)));
        }

        return filtered;
    }

    private static List<ICardModel> Shuffle (List<ICardModel> source)
    {
        return source.OrderBy(_ => Guid.NewGuid()).ToList();
    }

    private List<ICardModel> GetAvailableModels ()
    {
        List<ICardModel> result = new();

        bool ballsFull = _playerCardHolder.Balls.Count() >= _playerCardHolder.MaxBallCout;
        bool artefactsFull = _playerCardHolder.Artefacts.Count() >= _playerCardHolder.MaxArtefactCout;

        if (ballsFull)
        {
            AddUpgradable(_playerCardHolder.Balls, result);
        }
        else
        {
            Dictionary<BallType, BallModel> ballByType = _ballsRepository.AllModels.Values
                .ToDictionary(b => b.BallConfig.BallType);

            foreach (BallModel ball in ballByType.Values)
            {
                if (ball.BallConfig.BallType == BallType.Base || ball.BallConfig.IsPlayerBall == false)
                {
                    continue;
                }

                if (IsAvailable(ball, ballByType))
                {
                    result.Add(ball);
                }
            }
        }

        if (artefactsFull)
        {
            AddUpgradable(_playerCardHolder.Artefacts, result);
        }
        else
        {
            foreach (ArtefactModel artefact in _artefactsRepository.AllModels.Values)
            {
                if (artefact.IsOpen && artefact.InGameLevel < artefact.MaxInGameLevel)
                {
                    result.Add(artefact);
                }
            }
        }

        return result;
    }

    private static void AddUpgradable<T> (IEnumerable<T> items, List<ICardModel> result) where T : ICardModel
    {
        foreach (T item in items)
        {
            if (item.InGameLevel < item.MaxInGameLevel)
            {
                result.Add(item);
            }
        }
    }

    private bool IsAvailable (BallModel ball, Dictionary<BallType, BallModel> ballByType)
    {
        if (ball.InGameLevel >= ball.MaxInGameLevel)
            return false;

        if (ball.BallConfig.Rarity >= Rarity.Rare && ball.IsOpen == false)
            return false;

        if (ball.BallConfig.IsRoot)
            return true;

        foreach (BallType parentType in ball.BallConfig.ParentTypes)
        {
            if (ballByType.TryGetValue(parentType, out BallModel parent) == false || parent.IsOpen == false)
                return false;
        }

        return true;
    }

    private List<ICardModel> SelectCardsByRarityChance (List<ICardModel> cards, int count)
    {
        List<ICardModel> selectedCards = new();
        List<CardWeight> weightedList = BuildWeightedList(cards);

        for (int i = 0; i < count && weightedList.Count > 0; i++)
        {
            int chosenIndex = PickWeightedIndex(weightedList);

            if (chosenIndex < 0)
                continue;

            selectedCards.Add(weightedList[chosenIndex].Card);
            weightedList.RemoveAt(chosenIndex);
        }

        return selectedCards;
    }

    private List<CardWeight> BuildWeightedList (List<ICardModel> cards)
    {
        List<CardWeight> weightedList = new();

        foreach (ICardModel card in cards)
        {
            int sameRarityCount = cards.Count(c => c.Config.Rarity == card.Config.Rarity);
            float weight = _settings.RarityChances[card.Config.Rarity] / sameRarityCount;
            weightedList.Add(new(weight, card));
        }

        return weightedList;
    }

    private static int PickWeightedIndex (List<CardWeight> weightedList)
    {
        float totalWeight = weightedList.Sum(x => x.Weight);
        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int j = 0; j < weightedList.Count; j++)
        {
            cumulative += weightedList[j].Weight;

            if (roll <= cumulative)
            {
                return j;
            }
        }

        return -1;
    }

    private readonly struct CardWeight
    {
        public readonly float Weight;
        public readonly ICardModel Card;

        public CardWeight (float weight, ICardModel card)
        {
            Card = card;
            Weight = weight;
        }
    }

    private List<CardSelectionEntry> BuildFallbackSelection ()
    {
        List<ICardModel> pool = new();

        pool.AddRange(_weaponRepository.AllModels.Values);
        pool.Remove(_weaponRepository.AllModels[ItemType.Base]);
        pool.AddRange(_armorRepository.AllModels.Values);
        pool.AddRange(_helmetRepository.AllModels.Values);

        pool = pool.Where(c => c.Level < c.MaxLevel).ToList();

        if (pool.Count == 0)
            return BuildGoldOnlySelection();

        List<ICardModel> chosen = SelectCardsByRarityChance(Shuffle(pool), _settings.CardsPerSelect);

        if (chosen.Count == 0)
            return BuildGoldOnlySelection();

        List<CardSelectionEntry> result = chosen
            .Select(c => CardSelectionEntry.Equipment(c, amount: 1))
            .ToList();

        int goldIndex = Random.Range(0, result.Count);
        int goldAmount = GetGoldPrice(result[goldIndex].Model.Config.Rarity);

        result[goldIndex] = CardSelectionEntry.Gold(goldAmount);

        _lastShownCards = new HashSet<ICardModel>(chosen);

        return result;
    }

    private List<CardSelectionEntry> BuildGoldOnlySelection ()
    {
        List<CardSelectionEntry> result = new();

        for (int i = 0; i < _settings.CardsPerSelect; i++)
        {
            Rarity rarity = PickRandomRarity();
            int goldAmount = GetGoldPrice(rarity);
            result.Add(CardSelectionEntry.Gold(goldAmount));
        }

        return result;
    }

    private Rarity PickRandomRarity ()
    {
        float total = _settings.RarityChances.Values.Sum();
        if (total <= 0f)
        {
            return Rarity.Common;
        }

        float roll = Random.Range(0f, total);
        float cumulative = 0f;

        foreach (KeyValuePair<Rarity, float> kvp in _settings.RarityChances)
        {
            cumulative += kvp.Value;

            if (roll <= cumulative)
            {
                return kvp.Key;
            }
        }

        return Rarity.Common;
    }

    private int GetGoldPrice (Rarity rarity)
    {
        return _gameConfig.UpgradePriceByRarity.TryGetValue(rarity, out int price) ? price : 0;
    }

    public bool HasEquipmentFallback ()
    {
        return _weaponRepository.AllModels.Values.Any(c => c.Level < c.MaxLevel)
            || _armorRepository.AllModels.Values.Any(c => c.Level < c.MaxLevel)
            || _helmetRepository.AllModels.Values.Any(c => c.Level < c.MaxLevel);
    }
}