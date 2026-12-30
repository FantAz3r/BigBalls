using System.Collections.Generic;
using BigBalls.Services;
using BigBalls.StaticData;
using BigBalls.UI;
using UnityEngine;
using VContainer;

public class MergeWindow : MonoBehaviour
{
    private readonly List<CardView> _spawned = new();
    private readonly List<SplitingCard> _spawnedSlots = new();
    private readonly List<Transform> _panels = new();

    [SerializeField] private CardView _cardPrefab;
    [SerializeField] private SplitingCard _slotPrefab;
    [SerializeField] private RectTransform _mergePanelPrefab;
    [SerializeField] private RectTransform _content;
    [SerializeField] private Transform _slotsRoot;
    [SerializeField] private Transform _mergeInfoRoot;
    //[SerializeField] private RectTransform _handle;
    //[SerializeField] private RectTransform _rightArrow;
    //[SerializeField] private RectTransform _leftArrow;
    [SerializeField] private Sprite _x;
    [SerializeField] private float _xScale = 0.6f;

    private PlayerCardHolder _cardHolder;
    private BallRepository _ballRepository;
    private SplitingPanel _splitingPanel;
    private IWindowService _windowService;
    private IMergeService _mergeService;
    private IPoolService _poolService;
    private IUIFactory _uIFactory;

    [Inject]
    public void Construct (IMergeService mergeService, BallRepository ballRepository, IPoolService poolService, IUIFactory uIFactory, IWindowService windowService)
    {
        _mergeService = mergeService;
        _ballRepository = ballRepository;
        _poolService = poolService;
        _uIFactory = uIFactory;
        _windowService = windowService;
    }

    public void Init (PlayerCardHolder cardHolder)
    {
        _cardHolder = cardHolder;
        _splitingPanel = _uIFactory.Get<SplitingPanel>();
    }

    public void Open ()
    {
        gameObject.SetActive(true);
        Refresh();
    }

    public void Close ()
    {
        gameObject.SetActive(false);

        foreach (var card in _spawned)
        {
            _poolService.Release(card);
        }

        foreach (var slot in _spawnedSlots)
        {
            _poolService.Release(slot);
        }

        foreach (var panel in _panels)
        {
            _poolService.Release(panel);
        }

        _panels.Clear();
        _spawnedSlots.Clear();
        _spawned.Clear();
        _windowService.Open<HUD>();
        _splitingPanel.Close();
    }

    private void Refresh ()
    {
        var count = _mergeService.GetAvailableMerges().Count;
        _content.sizeDelta = new Vector2(count * 440, _content.sizeDelta.y);

        foreach (var ball in _mergeService.GetAvailableMerges())
        {
            var card = _poolService.Get(_cardPrefab, _slotsRoot);
            card.Init(_cardHolder);
            card.Render(ball);
            card.Selected += OnMergeClicked;
            card.AdvButton.gameObject.SetActive(false);
            _spawned.Add(card);

            if (card.Model is not BallModel ballmodel)
                return;

            Transform parent = _poolService.Get(_mergePanelPrefab, _mergeInfoRoot);

            for (int i = 0; i < ballmodel.BallConfig.ParentTypes.Count; i++)
            {
                _panels.Add(parent);
                SplitingCard slot = _poolService.Get(_slotPrefab, parent);

                BallType ballType = ballmodel.BallConfig.ParentTypes[i];
                BallModel parentBall = _ballRepository.AllModels[ballType];
                slot.RenderReward(parentBall.Config.Icon);
                _spawnedSlots.Add(slot);

                if (i + 1 < ballmodel.BallConfig.ParentTypes.Count)
                {
                    SplitingCard mergeMark = _poolService.Get(_slotPrefab, parent);
                    mergeMark.RenderReward(_x);
                    mergeMark.transform.localScale = Vector3.one * _xScale;
                    _spawnedSlots.Add(mergeMark);
                }
            }
        }
    }

    private void OnMergeClicked (CardView target)
    {
        if (target.Model is not BallModel ballModel)
            return;

        Close();

        foreach (var parentType in ballModel.BallConfig.ParentTypes)
        {
            var parent = _ballRepository.AllModels[parentType];
            _cardHolder.Remove(parent);
        }

        target.Selected -= OnMergeClicked;
    }
}