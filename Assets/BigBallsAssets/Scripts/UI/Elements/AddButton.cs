using System;
using BigBalls.Services;
using BigBalls.UI;
using VContainer;

public class AddButton : ButtonClickHandler
{
    private IADVServise _aDVServise;
    private AdvId _cardReward;
    private Action _action;

    [Inject]
    public void Construct (IADVServise aDVServise) => _aDVServise = aDVServise;

    public void SetRewardAction (Action action, AdvId advId)
    {
        _action = action;
        _cardReward = advId;

        if (_aDVServise.CanShowRewardADV(advId) == false)
            gameObject.SetActive(false);
        else
            gameObject.SetActive(true);
    }

    protected override void OnClick ()
    {
        if(_action != null)
            _aDVServise.TryShowRewardADV(_cardReward, _action);
    }
}
