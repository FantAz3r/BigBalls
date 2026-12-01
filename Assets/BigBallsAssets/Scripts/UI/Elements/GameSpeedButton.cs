using BigBalls.Services;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class GameSpeedButton : ButtonClickHandler
{
    [SerializeField] private int _multiplier = 2;

    private ITimeService _timeService;
    private IBoosterService _boosterService;

    [Inject]
    public void Construct (ITimeService timeService, IBoosterService boosterService)
    {
        _timeService = timeService;
        _boosterService = boosterService;
    }

    protected override void OnClick ()
    {
        if (!_boosterService.IsActive(_multiplier))
        {
            _boosterService.RequestSpeedBooster(_multiplier);
            return;
        }
        _timeService.SetTimescale(_multiplier);
    }

    private void OnEnable ()
    {
        if (_boosterService)
        {
            bool active = _boosterService.IsActive(_multiplier);
            Button.interactable = active == false;
        }
    }
}