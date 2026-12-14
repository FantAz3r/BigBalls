using Assets.BigBallsAssets.Scripts.Data.Constant;
using VContainer;

public class ResurectButton : AddButton
{
    private Resurecter _resurecter;

    [Inject]
    public void Construcr(Resurecter resurecter)
    {
        _resurecter = resurecter;
    }

    private void OnEnable()
    {
        SetRewardAction(() => _resurecter.Resurect(), AdRewardID.Resurrect);
    }
}
