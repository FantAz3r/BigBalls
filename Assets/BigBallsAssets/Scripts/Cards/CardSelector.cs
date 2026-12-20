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

    private PlayerCardHolder _playerCardHolder;
    private List<ICardModel> _currentCards = new();
    private HashSet<ICardModel> _lastShownCards = new();

    public CardSelector(
        BallRepository ballsRepository,
        ArtefactsRepository artefactsRepository,
        IResourceLoader resourceLoader)
    {
        _ballsRepository = ballsRepository;
        _artefactsRepository = artefactsRepository;
        _settings = resourceLoader.Load<GameConfig>().CardSelectorSettings;
    }

    public void Init(PlayerCardHolder playerCardHolder)
    {
        _playerCardHolder = playerCardHolder;
    }

    public IEnumerable<ICardModel> GetCardsForSelection()
    {
        if (_currentCards != null && _currentCards.Count > 0)
        {
            return _currentCards;
        }

        List<ICardModel> availableCards = GetAvailableModels();
        List<ICardModel> filtered = availableCards
            .Where(card => !_lastShownCards.Contains(card))
            .ToList();

        if (filtered.Count < _settings.CardsPerSelect)
        {
            List<ICardModel> fallback = availableCards
                .Where(card => _lastShownCards.Contains(card))
                .ToList();

            filtered.AddRange(fallback);
        }

        if (filtered.Count == 0)
        {
            throw new InvalidOperationException();
        }

        int countToSelect = Math.Min(_settings.CardsPerSelect, filtered.Count);
        List<ICardModel> shuffledModels = filtered.OrderBy(x => Guid.NewGuid()).ToList();

        _currentCards = SelectCardsByRarityChance(shuffledModels, countToSelect);
        _lastShownCards = new HashSet<ICardModel>(_currentCards);

        return _currentCards;
    }

    public void SaveCurrentCards(List<ICardModel> cardModels)
    {
        _currentCards = cardModels;
    }

    private List<ICardModel> GetAvailableModels()
    {
        List<ICardModel> result = new();

        bool ballsFull = _playerCardHolder.Balls.Count() >= _playerCardHolder.MaxBallCout;
        bool artefactsFull = _playerCardHolder.Artefacts.Count() >= _playerCardHolder.MaxArtefactCout;

        if (ballsFull)
        {
            result.AddRange(_playerCardHolder.Balls);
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
            result.AddRange(_playerCardHolder.Artefacts);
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

    private bool IsAvailable(BallModel ball, Dictionary<BallType, BallModel> ballByType)
    {
        if (ball.InGameLevel >= ball.MaxInGameLevel)
        {
            return false;
        }

        if (ball.BallConfig.Rarity >= Rarity.Rare && ball.IsOpen == false)
        {
            return false;
        }

        if (ball.BallConfig.IsRoot)
        {
            return true;
        }

        foreach (BallType parentType in ball.BallConfig.ParentTypes)
        {
            if (ballByType.TryGetValue(parentType, out BallModel parent) == false || parent.IsOpen == false)
            {
                return false;
            }
        }

        return true;
    }

    private List<ICardModel> SelectCardsByRarityChance(List<ICardModel> cards, int count)
    {
        List<ICardModel> selectedCards = new();
        List<CardWeight> weightedList = new();

        foreach (ICardModel card in cards)
        {
            int sameRarityCount = cards.Count(c => c.Config.Rarity == card.Config.Rarity);
            float weight = _settings.RarityChances[card.Config.Rarity] / sameRarityCount;

            weightedList.Add(new(weight, card));
        }

        for (int i = 0; i < count && weightedList.Count > 0; i++)
        {
            int chosenIndex = -1;
            float cumulative = 0f;
            ICardModel chosen = null;

            float totalWeight = weightedList.Sum(x => x.Weight);
            float roll = Random.Range(0f, totalWeight);

            for (int j = 0; j < weightedList.Count; j++)
            {
                cumulative += weightedList[j].Weight;

                if (roll <= cumulative)
                {
                    chosen = weightedList[j].Card;
                    chosenIndex = j;

                    break;
                }
            }

            if (chosen == null)
            {
                continue;
            }

            selectedCards.Add(chosen);
            weightedList.RemoveAt(chosenIndex);
        }

        return selectedCards;
    }

    private readonly struct CardWeight
    {
        public readonly float Weight;
        public readonly ICardModel Card;

        public CardWeight(float weight, ICardModel card)
        {
            Card = card;
            Weight = weight;
        }
    }
}
