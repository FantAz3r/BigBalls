using System.Collections;
using BigBalls.Infrastructure;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class HudTutorial : MonoBehaviour
{
    [SerializeField] private GameTutorial _tutorialPanel;
    [SerializeField] private PlayerSlots _slots;
    [SerializeField] private ComboViewer _comboViewer;

    [SerializeField] private HighliterUI _expSlider;
    [SerializeField] private HighliterUI _expSliderTip;

    [SerializeField] private HighliterUI _comboCounter;
    [SerializeField] private HighliterUI _comboCounterTip;

    [SerializeField] private HighliterUI _artefacts;
    [SerializeField] private HighliterUI _artefactsTip;

    [SerializeField] private HighliterUI _balls;
    [SerializeField] private HighliterUI _ballsTip;

    [SerializeField] private HighliterUI _score;
    [SerializeField] private HighliterUI _scoreTip;

    [SerializeField] private HighliterUI _wallet;
    [SerializeField] private HighliterUI _walletTip;

    [SerializeField] private HighliterUI _waveSlider;
    [SerializeField] private HighliterUI _waveSliderTip;


    private IPlayerExperience _playerExperience;
    private IWalletModel _walletModel;
    private LevelTimeline _levelTimeline;
    private ScoreCounter _scoreCounter;
    private CreateLevelState _createLevelState;
    private Coroutine _waitActiveCoroutine;
    private ICoroutineRunner _coroutineRunner;
    private bool _isInited;

    private HighliterUI _currentTip;
    private HighliterUI _currentUIElement;


    private void Awake ()
    {
        if (_isInited == false)
            return;

        if (_createLevelState.CurrentLevel != LevelID.Level0)
            return;

        _expSlider.Disable();
        _artefacts.Disable();
        _balls.Disable();
        _score.Disable();
        _wallet.Disable();
        _waveSlider.Disable();

        _comboViewer.PopUp += OnViewCombo;
        _playerExperience.ValueChanged += OnExpAdded;
        _walletModel.OnValueChanged += OnCoinAdded;
        _levelTimeline.LevelStarted += OnLevelStarted;
        _slots.OnArtefactsWindowRequested += OnArtefactAdded;
        _slots.OnBallsWindowRequested += OnBallAdded;
        _scoreCounter.ScoreAdded += OnScoreAdded;
    }

    private void OnDestroy ()
    {
        _comboViewer.PopUp -= OnViewCombo;
        _playerExperience.ValueChanged -= OnExpAdded;
        _walletModel.OnValueChanged -= OnCoinAdded;
        _levelTimeline.LevelStarted -= OnLevelStarted;
        _slots.OnArtefactsWindowRequested += OnArtefactAdded;
        _slots.OnBallsWindowRequested -= OnBallAdded;
        _scoreCounter.ScoreAdded -= OnScoreAdded;

        if (_waitActiveCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_waitActiveCoroutine);
            _waitActiveCoroutine = null;
        }
    }

    [Inject]
    public void Construct (
        IPlayerExperience playerExperience,
        IWalletModel walletModel,
        LevelTimeline levelTimeline,
        ScoreCounter scoreCounter,
        CreateLevelState createLevelState,
        ICoroutineRunner coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
        _playerExperience = playerExperience;
        _walletModel = walletModel;
        _levelTimeline = levelTimeline;
        _scoreCounter = scoreCounter;
        _createLevelState = createLevelState;
        _isInited = true;
    }

    private void OnBallAdded ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_balls, _ballsTip);
        _slots.OnBallsWindowRequested -= OnBallAdded;
    }

    private void OnArtefactAdded ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_artefacts, _artefactsTip);
        _slots.OnArtefactsWindowRequested -= OnArtefactAdded;
    }

    private void OnExpAdded ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_expSlider, _expSliderTip);
        _playerExperience.ValueChanged -= OnExpAdded;
    }

    private void OnCoinAdded (IWalletModel walletModel)
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_wallet, _walletTip);
        _walletModel.OnValueChanged -= OnCoinAdded;
    }

    private void OnLevelStarted ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_waveSlider, _waveSliderTip);
        _levelTimeline.LevelStarted -= OnLevelStarted;
    }

    private void OnScoreAdded ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_score, _scoreTip);
        _scoreCounter.ScoreAdded -= OnScoreAdded;
    }

    private void OnViewCombo ()
    {
        _tutorialPanel.Clicked += CloseTip;
        EnableUIElement(_comboCounter, _comboCounterTip);
        _comboViewer.PopUp -= OnViewCombo;
    }

    private void CloseTip ()
    {
        _tutorialPanel.Clicked -= CloseTip;
        _tutorialPanel?.Close();

        _currentTip?.Disable();
        _currentTip = null;

        _currentUIElement?.Hide();
        _currentUIElement = null;
    }

    private void EnableUIElement (HighliterUI highliterUI, HighliterUI tip)
    {
        if (_waitActiveCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_waitActiveCoroutine);
            _waitActiveCoroutine = null;
        }

        _currentUIElement = highliterUI;
        _currentTip = tip;

        _waitActiveCoroutine = _coroutineRunner.StartCoroutine(WaitActiveAndEnable(highliterUI, tip));
    }

    private IEnumerator WaitActiveAndEnable (HighliterUI highliterUI, HighliterUI tip)
    {
        while (gameObject.activeInHierarchy == false)
            yield return null;

        if (highliterUI == null)
        {
            _waitActiveCoroutine = null;
            yield break;
        }

        _tutorialPanel.Open();
        _currentUIElement.Enable();
        _currentUIElement.Show();
        _currentTip?.Enable();

        _waitActiveCoroutine = null;
    }


}
