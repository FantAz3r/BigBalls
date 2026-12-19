using System;
using BigBalls.Services;

public class GameSpeedService : IGameSpeedService
{
    private const float EditTimescaleDuration = 0.3f;

    private readonly IBoosterService _boosters;
    private readonly ITimeService _timeService;
    private readonly IADVServise _adService;
    private readonly GameConfig _config;
    private int[] _group = { 2, 3 };

    public event Action<int> ConfirmationRequested;
    public event Action<int> SpeedChanged;

    public int CurrentSpeed { get; private set; } = 1;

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
    }

    public bool IsSpeedAvailable (int multiplier)
    {
        if (multiplier == 1)
            return true;

        if (_boosters.IsActive(multiplier))
            return true;

        if (multiplier == 2 && _boosters.IsActive(3))
            return true;

        return _adService.CanShowRewardADV(_config.TemporaryX3AdvId);
    }

    public void RequestSpeedChange (int multiplier)
    {
        if (IsSpeedAvailable(multiplier) == false)
            return;

        if (multiplier == 1)
        {
            TryActivateSpeed(1);
            return;
        }

        if (_boosters.IsActive(multiplier) || (multiplier == 2 && _boosters.IsActive(3)))
        {
            TryActivateSpeed(multiplier);
            return;
        }

        ConfirmationRequested?.Invoke(multiplier);
    }

    public void TryActivateSpeed (int multiplier)
    {
        if (multiplier == 1)
        {
            ApplySpeed(1);
            return;
        }

        if (_boosters.IsActive(multiplier))
        {
            ApplySpeed(multiplier);
            return;
        }

        if (multiplier == 2 && _boosters.IsActive(3))
        {
            ApplySpeed(3);
            return;
        }

        if (_adService.CanShowRewardADV(_config.TemporaryX3AdvId) == false)
            return;

        _adService.TryShowRewardADV(_config.TemporaryX3AdvId, () =>
        {
            bool activated = _boosters.TryActivateTemporaryGroup(_group, _config.TemporaryX3DurationSeconds);

            if (activated == false)
                return;

            ApplySpeed(multiplier);
        });
    }

    private void ApplySpeed (int multiplier)
    {
        if (CurrentSpeed == multiplier)
            return;

        CurrentSpeed = multiplier;
        _timeService.SmoothEditTimescale(multiplier, EditTimescaleDuration);
        SpeedChanged?.Invoke(multiplier);
    }
}