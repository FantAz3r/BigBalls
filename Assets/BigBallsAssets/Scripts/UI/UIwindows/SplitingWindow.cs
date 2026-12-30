using System.Collections.Generic;
using System.Linq;
using BigBalls.Services;
using BigBalls.UI;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class SplitingWindow : MonoBehaviour
{
    private readonly List<SplitingCard> _spawnedCards = new();
    private readonly List<Tween> _activeTweens = new();

    [Header("Upgrades")]
    [SerializeField] private int _minUpgrades = 1;
    [SerializeField] private int _maxUpgrades = 5;

    [SerializeField] private Sprite _goldSprite;

    [Header("UI")]
    [SerializeField] private SplitingCard _slotPrefab;
    [SerializeField] private RectTransform _upgradeContainer;
    [SerializeField] private Button _continueButton;

    [Header("Animation")]
    [SerializeField] private float _circleRadius = 250f;
    [SerializeField] private float _animationDuration = 0.6f;
    [SerializeField] private float _delayBetweenCards = 0.1f;
    [SerializeField] private Ease _animationEase = Ease.OutBack;
    [SerializeField] private SoundStruct _spawnSound;

    private SoundSpawner _spawner;
    private int _spawnCountOffset = 2;
    private SplitingPanel _splitingPanel;
    private PlayerCardHolder _cardHolder;
    private IPoolService _poolService;
    private IUIFactory _windowService;
    private IWalletModel _wallet;

    [field: SerializeField] public int MinGoldReward { get; private set; } = 75;
    [field: SerializeField] public int MaxGoldReward { get; private set; } = 150;

    [Inject]
    public void Construct (
        IPoolService poolService,
        IUIFactory windowService,
        IWalletModel wallet,
        SoundSpawner soundSpawner)
    {
        _poolService = poolService;
        _windowService = windowService;
        _wallet = wallet;
        _spawner = soundSpawner;
    }

    public void Init (PlayerCardHolder playerCardHolder)
    {
        _cardHolder = playerCardHolder;
        _splitingPanel = _windowService.Get<SplitingPanel>();
    }

    public void Open ()
    {
        ShowUpgrads();
        _continueButton.gameObject.SetActive(false);
    }

    public void Close ()
    {
        _windowService.Get<HUD>().Open();
        _splitingPanel.Close();
        ClearStats();
    }

    public bool CalculateCardsCount (out int minCount, out int maxCount, out List<ICardModel> cards)
    {
        minCount = 0;
        maxCount = 0;
        cards = _cardHolder.Cards
           .Where(card => card.MaxInGameLevel > card.InGameLevel)
           .ToList();

        if (cards.Count == 0)
        {
            return false;
        }

        int availableLevels = cards.Sum(card => card.MaxInGameLevel - card.InGameLevel);
        maxCount = Mathf.Min(_maxUpgrades, availableLevels);
        minCount = Mathf.Max(_minUpgrades, maxCount - _spawnCountOffset);
        return true;
    }

    private void ShowUpgrads ()
    {
        ClearStats();

        if (CalculateCardsCount(out int minCount, out int maxCount, out List<ICardModel> cards) == false)
        {
            ShowGoldReward();
            return;
        }

        var upgradePool = new List<ICardModel>();

        foreach (var card in cards)
        {
            int free = card.MaxInGameLevel - card.InGameLevel;
            for (int i = 0; i < free; i++)
                upgradePool.Add(card);
        }

        int totalUpgrades = Random.Range(minCount, maxCount + 1);
        totalUpgrades = Mathf.Min(totalUpgrades, upgradePool.Count);

        var selectedCards = new List<ICardModel>(totalUpgrades);

        for (int i = 0; i < totalUpgrades; i++)
        {
            int idx = Random.Range(0, upgradePool.Count);
            ICardModel target = upgradePool[idx];
            upgradePool.RemoveAt(idx);

            target.Upgrade();
            selectedCards.Add(target);
        }

        SpawnCardsInCircle(selectedCards);
    }

    private void SpawnCardsInCircle (List<ICardModel> cards)
    {
        int cardCount = cards.Count;

        if (cardCount == 0)
            return;

        for (int i = 0; i < cardCount; i++)
        {
            SplitingCard card = CreateCard(cards[i].Config.Icon);
            AnimateCard(card, i, cardCount);
        }

        EnableContinueButtonAfter(cardCount);
    }

    private void ShowGoldReward ()
    {
        int goldAmount = Random.Range(MinGoldReward, MaxGoldReward + 1);

        SplitingCard card = CreateCard(_goldSprite, goldAmount);
        AnimateCard(card, 0, 1);
        EnableContinueButtonAfter(1);

        _wallet.AddCoins(goldAmount);
    }

    private SplitingCard CreateCard (Sprite icon, int amount = 0)
    {
        SplitingCard card = _poolService.Get(_slotPrefab, _upgradeContainer);

        card.transform.DOKill(true);
        DOTween.Kill(card);

        RectTransform rt = card.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = _upgradeContainer.rect.center;
        rt.localScale = Vector3.zero;

        card.RenderReward(icon, amount);
        _spawnedCards.Add(card);

        return card;
    }

    private void AnimateCard (SplitingCard card, int index, int cardCount)
    {
        RectTransform cardTransform = card.GetComponent<RectTransform>();

        Vector2 targetPosition = CalculateCirclePosition(index, cardCount, _circleRadius);

        Sequence seq = DOTween.Sequence()
            .AppendInterval(index * _delayBetweenCards)
            .AppendCallback(() => _spawner.Spawn(_spawnSound, index, cardCount))
            .Append(cardTransform
                    .DOAnchorPos(targetPosition, _animationDuration)
                    .SetEase(_animationEase))
            .Join(cardTransform
                    .DOScale(Vector3.one, _animationDuration)
                    .SetEase(Ease.OutBack))
            .SetUpdate(true);

        seq.SetTarget(card);
        _activeTweens.Add(seq);
    }

    private void EnableContinueButtonAfter (int cardCount)
    {
        float delay = (cardCount - 1) * _delayBetweenCards + _animationDuration;

        Tween t = DOVirtual.DelayedCall(delay, () => _continueButton.gameObject.SetActive(true))
            .SetUpdate(true);

        t.SetTarget(_continueButton);
        _activeTweens.Add(t);
    }

    private Vector2 CalculateCirclePosition (int index, int cardCount, float radius)
    {
        float angleStep = 360f / cardCount;
        float angle = 90f - index * angleStep;
        float angleInRadians = angle * Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(angleInRadians) * radius,
            Mathf.Sin(angleInRadians) * radius);
    }

    private void ClearStats ()
    {
        foreach (Tween t in _activeTweens)
        {
            if (t != null && t.IsActive())
                t.Kill();
        }
        _activeTweens.Clear();

        DOTween.Kill(_upgradeContainer);

        foreach (SplitingCard card in _spawnedCards)
        {
            if (card == null)
                continue;

            card.transform.DOKill(true);
            DOTween.Kill(card);
            card.gameObject.SetActive(false);
            _poolService.Release(card);
        }

        _spawnedCards.Clear();

        for (int i = _upgradeContainer.childCount - 1; i >= 0; i--)
        {
            Transform child = _upgradeContainer.GetChild(i);

            if (child.gameObject.activeSelf)
                child.gameObject.SetActive(false);
        }

        _continueButton.gameObject.SetActive(false);
    }
}