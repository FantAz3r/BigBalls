using System.Collections;
using System.Collections.Generic;
using BigBalls.Infrastructure;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class HudTutorial : MonoBehaviour
{
    [SerializeField] private bool _showTotorial = false;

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
    private ITimeService _timeService;
    private ISaveService _saveService;
    private LevelTimeline _levelTimeline;
    private ScoreCounter _scoreCounter;
    private CreateLevelState _createLevelState;
    private Coroutine _waitActiveCoroutine;
    private ICoroutineRunner _coroutineRunner;
    private bool _isInited;

    private readonly Queue<TipRequest> _queue = new();
    private TipRequest _current;
    private bool _isShowing;
    private bool _tutorialClosed;
    private bool _isTransitioning;

    private struct TipRequest
    {
        public HighliterUI Element;
        public HighliterUI Tip;

        public TipRequest (HighliterUI element, HighliterUI tip)
        {
            Element = element;
            Tip = tip;
        }
    }

    private void Awake ()
    {
        if (_showTotorial == false)
            return;

        if (_isInited == false)
            return;

        if (_createLevelState.CurrentLevel != LevelID.Level0)
            return;

        if (_saveService.GameProgress.TrainingLevelComplite)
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

        _tutorialClosed = _tutorialPanel.IsTutorialShowed;
        if (!_tutorialClosed)
            _tutorialPanel.Clicked += OnTutorialClosed;
    }

    private void OnTutorialClosed ()
    {
        _tutorialPanel.Clicked -= OnTutorialClosed;
        _tutorialClosed = true;

        if (!_isShowing && _queue.Count > 0)
            ShowNext();
    }

    private void OnDestroy ()
    {
        _comboViewer.PopUp -= OnViewCombo;
        _playerExperience.ValueChanged -= OnExpAdded;
        _walletModel.OnValueChanged -= OnCoinAdded;
        _levelTimeline.LevelStarted -= OnLevelStarted;
        _slots.OnArtefactsWindowRequested -= OnArtefactAdded;
        _slots.OnBallsWindowRequested -= OnBallAdded;
        _scoreCounter.ScoreAdded -= OnScoreAdded;
        _tutorialPanel.Clicked -= OnTutorialClosed;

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
        ICoroutineRunner coroutineRunner,
        ITimeService timeService,
        ISaveService saveService)
    {
        _coroutineRunner = coroutineRunner;
        _playerExperience = playerExperience;
        _walletModel = walletModel;
        _levelTimeline = levelTimeline;
        _scoreCounter = scoreCounter;
        _createLevelState = createLevelState;
        _timeService = timeService;
        _saveService = saveService;
        _isInited = true;
    }

    private void OnBallAdded ()
    {
        _slots.OnBallsWindowRequested -= OnBallAdded;
        Enqueue(_balls, _ballsTip);
    }

    private void OnArtefactAdded ()
    {
        _slots.OnArtefactsWindowRequested -= OnArtefactAdded;
        Enqueue(_artefacts, _artefactsTip);
    }

    private void OnExpAdded ()
    {
        _playerExperience.ValueChanged -= OnExpAdded;
        Enqueue(_expSlider, _expSliderTip);
    }

    private void OnCoinAdded (IWalletModel walletModel)
    {
        _walletModel.OnValueChanged -= OnCoinAdded;
        Enqueue(_wallet, _walletTip);
    }

    private void OnLevelStarted ()
    {
        _levelTimeline.LevelStarted -= OnLevelStarted;
        Enqueue(_waveSlider, _waveSliderTip);
    }

    private void OnScoreAdded ()
    {
        _scoreCounter.ScoreAdded -= OnScoreAdded;
        Enqueue(_score, _scoreTip);
    }

    private void OnViewCombo ()
    {
        _comboViewer.PopUp -= OnViewCombo;
        Enqueue(_comboCounter, _comboCounterTip);
    }

    private void Enqueue (HighliterUI element, HighliterUI tip)
    {
        if (element == null)
            return;

        _queue.Enqueue(new TipRequest(element, tip));

        if (_tutorialClosed && !_isShowing)
            ShowNext();
    }

    private void ShowNext ()
    {
        if (_isTransitioning)
            return;

        if (_queue.Count == 0)
        {
            _isShowing = false;
            _current = default;
            return;
        }

        _isTransitioning = true;
        _isShowing = true;
        _current = _queue.Dequeue();

        if (_waitActiveCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_waitActiveCoroutine);
            _waitActiveCoroutine = null;
        }

        _tutorialPanel.Open();
        _waitActiveCoroutine = _coroutineRunner.StartCoroutine(WaitActiveAndEnable(_current));
    }

    private IEnumerator WaitActiveAndEnable (TipRequest request)
    {
        while (gameObject.activeInHierarchy == false)
            yield return null;

        if (request.Element == null)
        {
            _waitActiveCoroutine = null;
            _isTransitioning = false;
            ShowNext();
            yield break;
        }

        _timeService.StopGame();
        request.Element.Enable();
        request.Element.Show();
        request.Tip?.Enable();

        _waitActiveCoroutine = null;
        _isTransitioning = false;
    }

    public void CloseTip ()
    {
        if (_waitActiveCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_waitActiveCoroutine);
            _waitActiveCoroutine = null;
        }

        _current.Element?.Hide();
        _current.Tip?.Disable();
        _current = default;

        ShowNext();
    }
}