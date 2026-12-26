using System;
using System.Collections.Generic;
using System.Linq;
using Assets.BigBallsAssets.Scripts.ScriptableObject.Datas;
using BigBalls.Localization;
using BigBalls.Services;
using BigBalls.UI;
using TMPro;
using UnityEngine;
using VContainer;

public class CardSelectionMenu : PauseWindow
{
    private CardSelectorSettings _settings;

    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private RectTransform _buttonsParent;
    [SerializeField] private RerollButton _rollButton;

    [Header("Appear Stagger")]
    [SerializeField] private float _appearStagger = 0.08f;

    private CardView _cardPrefab;
    private CardSelector _selector;
    private List<CardView> _cardsButtons;
    private List<CardSelectionEntry> _currentEntries;

    private IUIFactory _uIFactory;
    private IPoolService _poolService;
    private IPlayerExperience _playerExperience;
    private PlayerCardHolder _playerCardHolder;
    private bool _isTransitioning;

    private void Awake ()
    {
        if (_playerExperience != null)
        {
            _playerExperience.LevelUpped += OpenMenu;
        }
    }

    private void OnDisable ()
    {
        if (_cardsButtons == null)
            return;

        foreach (CardView button in _cardsButtons)
        {
            if (button == null)
                continue;

            button.Selected -= CloseMenu;
            button.Rewarded -= Rerender;
        }

        _cardsButtons.Clear();
        _currentEntries = null;
    }

    private void OnDestroy ()
    {
        if (_playerExperience != null)
        {
            _playerExperience.LevelUpped -= OpenMenu;
        }
    }

    [Inject]
    public void Construct (
        IUIFactory uIFactory,
        IResourceLoader resourceLoader,
        CardSelector cardSelector,
        IPlayerExperience playerExperienceModel,
        IPoolService poolService)
    {
        _uIFactory = uIFactory;
        _selector = cardSelector;
        _poolService = poolService;
        _playerExperience = playerExperienceModel;
        _cardPrefab = resourceLoader.Load<CardView>();
        _settings = resourceLoader.Load<GameConfig>().CardSelectorSettings;
    }

    public void Init (PlayerCardHolder playerCardHolder)
    {
        _playerCardHolder = playerCardHolder;
        _selector.Init(_playerCardHolder);
    }

    public void OpenMenu ()
    {
        _uIFactory.Get<HUD>().Close();
        base.Open();

        _levelText.text = $"{TextLocalizator.LevelUP} {_playerExperience.Level + 1}";

        if (_currentEntries == null)
        {
            _currentEntries = _selector.GetSelectionForMenu();
        }

        if (_currentEntries.Count == 0)
        {
            return;
        }

        _cardsButtons = CreateCards();
        ShowEntries(_currentEntries);
        UpdateRerollButton();
    }

    public void CloseMenu (CardView _)
    {
        if (_cardsButtons != null)
        {
            foreach (CardView button in _cardsButtons)
            {
                if (button == null)
                    continue;

                button.LockCard();
            }
        }

        _selector.SaveCurrentCards(null);
        ReleaseCards();
        CloseCardMenu();
    }

    public void Reroll ()
    {
        if (_isTransitioning)
        {
            return;
        }

        if (!CanReroll())
        {
            return;
        }

        _currentEntries = _selector.GetSelectionForReroll();

        if (_currentEntries.Count == 0)
        {
            return;
        }

        if (_cardsButtons == null || _cardsButtons.Count == 0)
        {
            _cardsButtons = CreateCards();
            ShowEntries(_currentEntries);
            UpdateRerollButton();
            return;
        }

        _isTransitioning = true;

        HideCards(() =>
        {
            _isTransitioning = false;
            _cardsButtons = CreateCards();
            ShowEntries(_currentEntries);
            UpdateRerollButton();
        });
    }

    private void HideCards (Action onComplete)
    {
        if (_cardsButtons == null || _cardsButtons.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        CardView[] snapshot = _cardsButtons.ToArray();

        int remaining = snapshot.Length;
        bool completed = false;

        void FinishOne ()
        {
            if (completed)
                return;

            remaining--;

            if (remaining <= 0)
            {
                completed = true;
                ReleaseCards();
                onComplete?.Invoke();
            }
        }

        foreach (CardView card in snapshot)
        {
            if (card == null)
            {
                FinishOne();
                continue;
            }

            card.Selected -= CloseMenu;
            card.Rewarded -= Rerender;
            card.PlayDisappear(FinishOne);
        }
    }

    private void ShowEntries (List<CardSelectionEntry> entries)
    {
        if (_cardsButtons == null || _cardsButtons.Count == 0)
        {
            _cardsButtons = CreateCards();
        }

        for (int i = 0; i < _cardsButtons.Count; i++)
        {
            bool active = i < entries.Count;
            _cardsButtons[i].SetActive(active);

            if (!active)
            {
                continue;
            }

            RenderEntry(_cardsButtons[i], entries[i]);

            _cardsButtons[i].PlayAppear(delay: i * _appearStagger);
            _cardsButtons[i].Selected += CloseMenu;
            _cardsButtons[i].Rewarded += Rerender;
        }
    }

    private void RenderEntry (CardView card, CardSelectionEntry entry)
    {
        if (entry.IsGold)
        {
            card.RenderGold(entry.GoldAmount);
        }
        else if (entry.IsEquipment)
        {
            card.RenderEquipment(entry.Model, entry.Amount);
        }
        else
        {
            card.Render(entry.Model);
        }
    }

    private List<CardView> CreateCards ()
    {
        int maxCardCount = _settings != null ? _settings.CardsPerSelect : 3;
        List<CardView> cards = new();

        for (int i = 0; i < maxCardCount; i++)
        {
            CardView card = _poolService.Get(_cardPrefab, _buttonsParent);
            card.Init(_playerCardHolder);
            cards.Add(card);
        }

        return cards;
    }

    private void Rerender ()
    {
        if (_cardsButtons == null || _currentEntries == null)
            return;

        for (int i = 0; i < _cardsButtons.Count && i < _currentEntries.Count; i++)
        {
            CardView card = _cardsButtons[i];

            if (card == null)
                continue;

            RenderEntry(card, _currentEntries[i]);
        }
    }

    private void ReleaseCards ()
    {
        if (_cardsButtons == null)
            return;

        foreach (CardView cardButton in _cardsButtons)
        {
            if (cardButton == null)
                continue;

            cardButton.Selected -= CloseMenu;
            cardButton.Rewarded -= Rerender;

            _poolService.Release(cardButton);
        }

        _cardsButtons.Clear();
    }

    private void CloseCardMenu ()
    {
        Close();
        _uIFactory.Get<HUD>().Open();
    }

    private bool CanReroll ()
    {
        if (_selector.AvailableCount > _settings.CardsPerSelect)
            return true;

        return _selector.HasEquipmentFallback();
    }

    private void UpdateRerollButton ()
    {
        if (_rollButton == null)
            return;

        _rollButton.SetActive(CanReroll());
    }
}