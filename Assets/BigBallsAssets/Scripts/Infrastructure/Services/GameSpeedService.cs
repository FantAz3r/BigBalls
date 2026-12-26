using System;
using System.Collections;
using BigBalls.Services;
using UnityEngine;

public class GameSpeedService : IGameSpeedService
{
    private const float EditTimescaleDuration = 0.3f;

    private readonly IBoosterService _boosters;
    private readonly ITimeService _timeService;
    private readonly IADVServise _adService;
    private readonly GameConfig _config;
    private readonly int[] _group = { 2, 3 };

    public event Action<int> ConfirmationRequested;
    public event Action<int> SpeedChanged;

    public int CurrentSpeed { get; private set; } = 1;

    private int _requestedSpeed = 1;
    private MonoBehaviour _coroutineHost;

    public GameSpeedService (
        IBoosterService boosters,
        ITimeService time,
        IADVServise ads,
        IResourceLoader loader)
    {
        _boosters = boosters;
        _timeService = time;
        _adService = ads;
        _config = loader.Load<GameConfig>();

        _boosters.BoosterActivated += OnBoosterChanged;
        _boosters.BoosterExpired += OnBoosterExpired;
    }

    public void SetCoroutineHost (MonoBehaviour host)
    {
        _coroutineHost = host;
    }

    public bool IsSpeedAvailable (int multiplier)
    {
        if (multiplier == 1)
            return true;

        if (IsBoosterCovered(multiplier))
            return true;

        return _adService.CanShowRewardADV(AdvId.TemporaryX3);
    }

    public void RequestSpeedChange (int multiplier)
    {
        if (IsSpeedAvailable(multiplier) == false)
            return;

        if (multiplier == 1 || IsBoosterCovered(multiplier))
        {
            SetRequestedSpeed(multiplier);
            return;
        }

        ConfirmationRequested?.Invoke(multiplier);
    }

    public void TryActivateSpeed (int multiplier)
    {
        if (multiplier == 1 || IsBoosterCovered(multiplier))
        {
            SetRequestedSpeed(multiplier);
            return;
        }

        if (_adService.CanShowRewardADV(AdvId.TemporaryX3) == false)
            return;

        _adService.TryShowRewardADV(AdvId.TemporaryX3, () =>
        {
            bool activated = _boosters.TryActivateTemporaryGroup(_group, _config.TemporaryX3DurationSeconds);

            if (activated == false)
                return;

            _requestedSpeed = multiplier;
            RecalculateSpeed();
        });
    }

    private void OnBoosterChanged (int multiplier)
    {
        RecalculateSpeed(force: true);
    }

    private void OnBoosterExpired (int multiplier)
    {
        if (_coroutineHost != null)
        {
            _coroutineHost.StartCoroutine(RecalculateNextFrame());
        }
        else
        {
            RecalculateSpeed(force: true);
        }
    }

    private IEnumerator RecalculateNextFrame ()
    {
        yield return null;
        RecalculateSpeed(force: true);
    }

    private void SetRequestedSpeed (int multiplier)
    {
        _requestedSpeed = multiplier;
        RecalculateSpeed();
    }

    private void RecalculateSpeed (bool force = false)
    {
        int maxAvailable = GetMaxAvailableSpeed();
        int effective = Math.Min(_requestedSpeed, maxAvailable);

        if (effective == CurrentSpeed && force == false)
            return;

        if (effective != CurrentSpeed)
            CurrentSpeed = effective;

        _timeService.SmoothEditTimescale(effective, EditTimescaleDuration);
        SpeedChanged?.Invoke(effective);
    }

    private int GetMaxAvailableSpeed ()
    {
        if (_boosters.IsActive(3))
            return 3;

        if (_boosters.IsActive(2))
            return 2;

        return 1;
    }

    private bool IsBoosterCovered (int multiplier)
    {
        if (_boosters.IsActive(multiplier))
            return true;

        return multiplier == 2 && _boosters.IsActive(3);
    }
}