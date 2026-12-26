using BigBalls.Services;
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
        SetRewardAction(() => _resurecter.Resurect(), AdvId.Resurrect);
    }
}
