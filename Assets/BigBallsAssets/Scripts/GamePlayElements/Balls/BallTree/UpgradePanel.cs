using BigBalls.GameplayObjects;
using BigBalls.Localization;
using BigBalls.Services;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class UpgradePanel : MonoBehaviour
{
    private const string None = "???";

    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private TMP_Text _level;
    [SerializeField] private ItemUpgradeButton _upgradeButton;
    [SerializeField] private RectTransform _statsParent;
    [SerializeField] private ExpSlider _expSlider;
    [SerializeField] private TMP_Text _updateText;
    [SerializeField] private TMP_Text _maxLevelText;

    private BallTreeNodeUI _node;
    private BallModel _cardModel;
    private StatTextHolder _statTextHolder;
    private List<StatTextHolder> _statTextHolders = new();
    private SoundSpawner _soundSpawner;
    private IBallUnlockService _ballUnlockService;
    private IPoolService _poolService;
    private ItemStat _noneStat = new ItemStat(None, 0);

    public event Action Upgraded;
    public event Action UpgradeFailed;

    private void Start() => gameObject.SetActive(false);

    private void OnDestroy()
    {
        _upgradeButton.Clicked -= Upgrade;

        if (_cardModel != null)
            _cardModel.Upgraded -= View;

    }

    [Inject]
    public void Construct(
        SoundSpawner soundSpawner,
        IBallUnlockService ballUnlockService,
        IPoolService poolService)
    {
        _soundSpawner = soundSpawner;
        _ballUnlockService = ballUnlockService;
        _poolService = poolService;
    }

    public void Init(StatTextHolder statTextHolder) => _statTextHolder = statTextHolder;

    public void SetNode(BallTreeNodeUI ballTreeNodeUI)
    {
        _node = ballTreeNodeUI;
        _cardModel = ballTreeNodeUI.BallModel;

        if (_cardModel != null)
            _cardModel.Upgraded -= View;

        _cardModel.Upgraded += View;

        this.Enable();
        _upgradeButton.Clicked -= Upgrade;
        _upgradeButton.Clicked += Upgrade;
        _upgradeButton.Init(_cardModel);

        bool isMaxLevel = _cardModel.NoneGameLevel == _cardModel.MaxNoneGameLevel;
        _upgradeButton.SetActive(isMaxLevel == false);
        _maxLevelText.SetActive(isMaxLevel);
        View(_cardModel);
    }

    public void View(ICardModel useles)
    {
        if (useles is not BallModel ballModel)
            return;

        ClearStats();

        bool isOpen = _cardModel.IsOpen;
        bool isMaxLevel = _cardModel.NoneGameLevel == _cardModel.MaxNoneGameLevel;
        bool canUnlock = _ballUnlockService.CanUnlock(ballModel);

        _expSlider.SetActive(isMaxLevel == false);
        _image.sprite = _cardModel.Config.Icon;
        _image.color = Color.white;
        _descriptionText.text = _cardModel.Description;
        _level.text = _cardModel.Level.ToString();
        _nameText.text = _cardModel.Name;

        string expText = $"{TextLocalizator.Damage}: {(int)_cardModel.ItemEXP} / {(int)_cardModel.EXPForNextLevel:0}";

        if (_expSlider)
            _expSlider.Render(_cardModel.ItemEXP, _cardModel.EXPForNextLevel, isOpen, expText);

        if (isOpen)
        {
            _updateText.text = TextLocalizator.Upgrade;
            RenderStats(_cardModel, isOpen);
        }
        else
        {
            _updateText.text = TextLocalizator.Unlock;

            if (canUnlock == false)
            {
                RenderLocked();
                InitStatTextHolder(_noneStat, false);
            }
            else
            {
                RenderStats(_cardModel, isOpen);
            }
        }

        Upgraded?.Invoke();
    }

    private void RenderLocked()
    {
        _image.color = Color.black;
        _nameText.text = None;
        _descriptionText.text = None;
        _level.text = None;

        _expSlider.Render(0, 1, false, $"{None}/{None}");

        _updateText.text = TextLocalizator.Locked;
    }

    private void RenderStats(BallModel ball, bool showNextLevel)
    {
        _statsParent.Enable();

        foreach (var item in ball.Config.GetEffectStats(ball.Level))
            InitStatTextHolder(item, showNextLevel);
    }

    private void InitStatTextHolder(ItemStat stat, bool showNextLevel)
    {
        StatTextHolder statTextHolder = _poolService.Get(_statTextHolder, _statsParent);
        statTextHolder.RenderText(stat, showNextLevel);
        _statTextHolders.Add(statTextHolder);
    }

    private void ClearStats() => Tools.ClearCollection(_statTextHolders);

    private void Upgrade()
    {
        if (_node.BallModel.IsOpen)
        {
            _node.UpdateConnections();
            bool isUpgradeComplite = _node.Upgrade();

            if (_node.BallModel.NoneGameLevel == _node.BallModel.MaxNoneGameLevel)
            {
                _upgradeButton.Disable();
                _expSlider.Disable();
                _maxLevelText.Enable();
                return;
            }

            if (isUpgradeComplite == false)
            {
                _expSlider.NotEnoughExp();
                _soundSpawner.Spawn(SoundType.Error);
                return;
            }

            _soundSpawner.Spawn(SoundType.Upgrade, _node.BallModel.NoneGameLevel - 1, _node.BallModel.MaxNoneGameLevel);
        }
        else
        {
            UpgradeFailed?.Invoke();
            _soundSpawner.Spawn(SoundType.Error);
            return;
        }

        _node.UpdateState();
        View(_cardModel);
    }
}