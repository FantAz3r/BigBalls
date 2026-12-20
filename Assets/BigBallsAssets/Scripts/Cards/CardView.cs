using System;
using System.Collections.Generic;
using Assets.BigBallsAssets.Scripts.Data.Constant;
using Assets.BigBallsAssets.Scripts.Services;
using AYellowpaper.SerializedCollections;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using BigBalls.Services;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private readonly List<StatTextHolder> _statTextHolders = new();

    [SerializeField] private Image _icon;
    [SerializeField] private Image _background;
    [SerializeField] private Image _descriptionPanel;

    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _descriptionText;

    [SerializeField] private Toggle _toggle;
    [SerializeField] private AddButton _advButton;

    [SerializeField] private RectTransform _statsParent;
    [SerializeField] private SoundStruct _appearSound;
    [SerializeField] private SerializedDictionary<Rarity, Color> _colorMap = new();

    private IADVServise _advService;
    private IPoolService _poolService;
    private SoundSpawner _soundSpawner;
    private CardViewAnimator _animator;
    private StatTextHolder _statTextHolder;
    private PlayerCardHolder _playerCardHolder;

    private bool _isSelected;

    public event Action Rewarded;
    public event Action<CardView> Selected;

    public AddButton AdvButton => _advButton;
    public ICardModel Model { get; private set; }

    private void OnEnable()
    {
        transform.localScale = Vector3.one;
    }

    private void OnDestroy()
    {
        _animator?.Clear(transform);
    }

    [Inject]
    public void Construct(
        IADVServise advService,
        IPoolService poolService,
        SoundSpawner soundSpawner,
        CardViewAnimator animator,
        IResourceLoader resourceLoader)
    {
        _animator = animator;
        _advService = advService;
        _poolService = poolService;
        _soundSpawner = soundSpawner;
        _statTextHolder = resourceLoader.Load<StatTextHolder>();
    }

    public void Init(PlayerCardHolder playerCardHolder)
    {
        _playerCardHolder = playerCardHolder;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_isSelected)
        {
            return;
        }

        _animator.PlayClickPop(transform);
        SelectCard();
        Selected?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _animator.PlayHoverEnter(transform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _animator.PlayHoverExit(transform);
    }

    public void LockCard()
    {
        _isSelected = true;
    }

    public void Render(ICardModel card)
    {
        ClearStats();
        bool hasPlayer = card.HasPlayer;

        Model = card;
        _background.color = _colorMap[card.Config.Rarity];
        _icon.sprite = card.Config.Icon;
        _nameText.text = card.Name;
        _levelText.text = hasPlayer ? (card.Level + 1).ToString() : TextLocalizator.New;
        _toggle.isOn = hasPlayer == false;

        if(_descriptionPanel)
            _descriptionPanel.SetActive(hasPlayer == false);

        _isSelected = false;
        _advButton.SetActive(_advService.CanShowRewardADV(AdRewardID.CardReward));
        _advButton.SetRewardAction(SelectCard, AdRewardID.CardReward);

        _descriptionText.text = card.Description;
        RenderStats(card);
    }

    public void SelectCard()
    {
        if (Model.HasPlayer == false)
        {
            _playerCardHolder.Add(Model);

            if(Model is BallModel)
                Model.OpenItem();

            Model.AddToPlayer();
        }
        else
        {
            Model.Upgrade();
        }

        Rewarded?.Invoke();
        transform.Disable();
    }

    public void PlayAppear(float delay = 0f)
    {
        _animator.PlayAppear(transform, delay, () => _soundSpawner.Spawn(_appearSound));
    }

    public void PlayDisappear(Action onComplete = null)
    {
        if (onComplete == null)
        {
            onComplete = OnComplete;
        }
        else
        {
            onComplete += OnComplete;
        }

        _animator.PlayDisappear(transform, onComplete);

        void OnComplete()
        {
            Destroy(gameObject);
        }
    }

    private void RenderStats(ICardModel card)
    {
        foreach (ItemStat item in card.GetStatsText(card.HasPlayer))
        {
            StatTextHolder statTextHolder = _poolService.Get(_statTextHolder, _statsParent);
            statTextHolder.RenderText(item, card.HasPlayer);
            _statTextHolders.Add(statTextHolder);
        }
    }

    private void ClearStats()
    {
        foreach (StatTextHolder item in _statTextHolders)
        {
            if (item != null)
            {
                _poolService.Release(item);
            }
        }

        _statTextHolders.Clear();
    }
}
