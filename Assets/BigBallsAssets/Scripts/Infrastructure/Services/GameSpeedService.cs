using BigBalls.Services;
using UnityEngine;

public class GameSpeedService : IGameSpeedService
{
    private readonly IBoosterService _boosters;
    private readonly ITimeService _timeService;
    private readonly IADVServise _adService;
    private readonly GameConfig _config;
    private int[] _group = { 2, 3 };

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

    public void TryActivateSpeed (int multiplier)
    {
        if (_boosters.IsActive(multiplier))
        {
            _timeService.SetTimescale(multiplier);
            return;
        }

        if (multiplier == 2 && _boosters.IsActive(3))
        {
            _timeService.SetTimescale(3);
            return;
        }

        if (_adService.CanShowRewardADV(_config.TemporaryX3AdvId) == false)
            return;

        _adService.TryShowRewardADV(_config.TemporaryX3AdvId, () =>
        {
            if (_boosters.TryActivateTemporaryGroup(_group, _config.TemporaryX3DurationSeconds))
                _timeService.SetTimescale(Mathf.Max(_group));
        });
    }
}
