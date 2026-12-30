using System.Collections.Generic;
using BigBalls.Infrastructure;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class MenuTutorial : MonoBehaviour
{
    [SerializeField] private TutorialPanel _tutorialPanel;
    [SerializeField] private ClickHand _clickHand;

    [SerializeField] private Button _playButton;
    [SerializeField] private Button _inventoryButton;
    [SerializeField] private Button _ballTreeButton;

    [SerializeField] private HighliterUI _inventoryHighliter;
    [SerializeField] private HighliterUI _ballTreeHighliter;

    private MainMenu _menu;
    private CreateLevelState _createLevelState;
    private ISaveService _saveService;

    [SerializeField] private List<HighliterUI> _stepHighlighters = new();

    [Inject]
    public void Construct (CreateLevelState createLevelState, ISaveService saveService)
    {
        _createLevelState = createLevelState;
        _saveService = saveService;
        _menu = GetComponent<MainMenu>();
    }

    private void OnEnable ()
    {
        if (_saveService == null || _createLevelState == null)
        {
            return;
        }

        if(_saveService.GameProgress.TrainingLevelComplite && _saveService.GameProgress.FirstLevelStarted)
        {
            ApplyUnlockAll();
            return;
        }

        ResetTutorial();

        bool level0Started = IsLevelStarted(LevelID.Level0);
        bool level1Started = IsLevelStarted(LevelID.Level1);

        if (!level0Started)
        {
            ApplyLockAllExceptPlay();
            return;
        }

        if (level1Started)
        {
            ApplyUnlockAll();
            _saveService.GameProgress.MenuTutorialStage = MenuTutorialStage.Completed;
            return;
        }

        ApplyUnlockAfterLevel0();

        MenuTutorialStage stage = _saveService.GameProgress.MenuTutorialStage;

        if (stage == MenuTutorialStage.None)
        {
            stage = MenuTutorialStage.NeedBallTree;
            _saveService.GameProgress.MenuTutorialStage = stage;
            _saveService.Save();
        }

        switch (stage)
        {
            case MenuTutorialStage.NeedBallTree:
                StartStep(MenuTutorialStage.NeedBallTree, showText: true);
                break;

            case MenuTutorialStage.NeedInventory:
                StartStep(MenuTutorialStage.NeedInventory, showText: true);
                break;

            case MenuTutorialStage.Completed:
                FinishTutorial();
                break;
        }
    }

    private void OnDisable ()
    {
        ResetTutorial();
    }

    private bool IsLevelStarted (LevelID levelId)
    {
        int id = (int) levelId;
        var data = _saveService.GameProgress.Levels.Find(l => l.LevelID == id);
        bool result = data != null && data.IsStarted;
        return result;
    }

    private void ApplyLockAllExceptPlay ()
    {
        _menu.SelectLevelButton.Disable();
        _menu.LeaderboardButton.Disable();
        _menu.InventoryButton.Disable();
        _menu.BallTreeButton.Disable();
        _menu.ShopButton.Disable();
    }

    private void ApplyUnlockAfterLevel0 ()
    {
        _menu.InventoryButton.Enable();
        _menu.BallTreeButton.Enable();

        _menu.SelectLevelButton.Disable();
        _menu.LeaderboardButton.Disable();
        _menu.ShopButton.Disable();

        _inventoryHighliter.Hide();
        _ballTreeHighliter.Hide();
    }

    private void ApplyUnlockAll ()
    {
        _menu.SelectLevelButton.Enable();
        _menu.LeaderboardButton.Enable();
        _menu.InventoryButton.Enable();
        _menu.BallTreeButton.Enable();
        _menu.ShopButton.Enable();
    }

    private void StartStep (MenuTutorialStage stage, bool showText)
    {
        _clickHand.Enable();
        _stepHighlighters.Clear();

        HighliterUI highlighter;
        Button button;

        if (stage == MenuTutorialStage.NeedBallTree)
        {
            highlighter = _ballTreeHighliter;
            button = _ballTreeButton;
            button.onClick.AddListener(OnBallTreeClicked);
        }
        else
        {
            highlighter = _inventoryHighliter;
            button = _inventoryButton;
            button.onClick.AddListener(OnInventoryClicked);
        }

        _stepHighlighters.Add(highlighter);
        _tutorialPanel.gameObject.SetActive(showText);

        if (showText)
        {
            _tutorialPanel.Clicked += OnFirstPanelClicked;
        }

        ShowHighlightAndHand(highlighter);
    }

    private void ShowHighlightAndHand (HighliterUI highlighter)
    {
        if (highlighter == null)
            return;

        highlighter.Show();
        _clickHand.PlayClick(highlighter.transform as RectTransform);
    }

    private void OnFirstPanelClicked ()
    {
        _tutorialPanel.Clicked -= OnFirstPanelClicked;
    }

    private void OnBallTreeClicked ()
    {
        _ballTreeButton.onClick.RemoveListener(OnBallTreeClicked);

        _saveService.GameProgress.MenuTutorialStage = MenuTutorialStage.NeedInventory;
        _saveService.Save();
    }

    private void OnInventoryClicked ()
    {
        _inventoryButton.onClick.RemoveListener(OnInventoryClicked);
        _saveService.GameProgress.MenuTutorialStage = MenuTutorialStage.Completed;
        _saveService.Save();

        FinishTutorial();
    }

    private void FinishTutorial ()
    {
        _tutorialPanel.Clicked -= OnFirstPanelClicked;
        _tutorialPanel.SetActive(false);
        _clickHand.Disable();
        _inventoryHighliter.Show();
        _ballTreeHighliter.Show();
        _stepHighlighters.Clear();
    }

    private void ResetTutorial ()
    {
        _ballTreeButton.onClick.RemoveListener(OnBallTreeClicked);
        _inventoryButton.onClick.RemoveListener(OnInventoryClicked);
        _tutorialPanel.Clicked -= OnFirstPanelClicked;

        foreach (var highlighter in _stepHighlighters)
        {
            highlighter?.Show();
        }

        _stepHighlighters.Clear();
    }
}