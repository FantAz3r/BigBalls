using BigBalls.Services;
using UnityEngine;
using VContainer;

public class BoosterShopPanel : MonoBehaviour
{
    private IBoosterService _boosterService;
    private GlobalWallet _wallet;
    private GameConfig _config;

    [Inject]
    public void Construct (IBoosterService boosterService, GlobalWallet wallet, IResourceLoader loader)
    {
        _boosterService = boosterService;
        _wallet = wallet;
        _config = loader.Load<GameConfig>();
    }

    public void Refresh()
    {

    }
}
