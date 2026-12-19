using System;
using BigBalls.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class GameSpeedButton : ButtonClickHandler
{
    private const float MaxDisplaySeconds = 60f * 60f * 99f;

    [SerializeField] private int _multiplier = 3;
    [SerializeField] private Image _lockedOverlay;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private Image _actualSpeedView;

    private IBoosterService _boosterService;
    private IGameSpeedService _gameSpeedService;

    [Inject]
    public void Construct (IBoosterService boosterService, IGameSpeedService gameSpeedService)
    {
        _boosterService = boosterService;
        _gameSpeedService = gameSpeedService;

        _boosterService.BoosterActivated += OnBoosterChanged;
        _boosterService.BoosterExpired += OnBoosterChanged;
        _gameSpeedService.SpeedChanged += OnSpeedChanged;
    }

    private void Start () => RefreshVisual();

    private void Update ()
    {
        if (_boosterService == null)
            return;

        if (!_boosterService.IsActive(_multiplier))
            return;

        float remaining = _boosterService.RemainingSeconds(_multiplier);

        if (remaining <= 0f)
            return;

        if (_timerText)
            _timerText.text = FormatTime(remaining);
    }

    private void OnDestroy ()
    {
        if (_boosterService != null)
        {
            _boosterService.BoosterActivated -= OnBoosterChanged;
            _boosterService.BoosterExpired -= OnBoosterChanged;
        }

        if (_gameSpeedService != null)
            _gameSpeedService.SpeedChanged -= OnSpeedChanged;
    }

    private void OnBoosterChanged (int multiplier)
    {
        if (multiplier == _multiplier)
            RefreshVisual();
    }

    private void OnSpeedChanged (int multiplier)
    {
        RefreshActualSpeedView();
    }

    private void RefreshVisual ()
    {
        bool active = _boosterService.IsActive(_multiplier);

        if (_lockedOverlay)
            _lockedOverlay.SetActive(active == false);

        if (_timerText)
        {
            _timerText.gameObject.SetActive(active);
            if (active)
                _timerText.text = FormatTime(_boosterService.RemainingSeconds(_multiplier));
        }

        RefreshActualSpeedView();
    }

    private void RefreshActualSpeedView ()
    {
        if (_actualSpeedView == null)
            return;

        bool isActual = _gameSpeedService != null && _gameSpeedService.CurrentSpeed == _multiplier;
        _actualSpeedView.SetActive(isActual);
    }

    protected override void OnClick ()
    {
        _gameSpeedService.RequestSpeedChange(_multiplier);
    }

    private static string FormatTime (float seconds)
    {
        if (float.IsInfinity(seconds) || seconds > MaxDisplaySeconds)
            return "∞";

        if (seconds <= 0f)
            return "00:00";

        return TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
    }
}