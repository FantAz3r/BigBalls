using BigBalls.Services;
using BigBalls.UI;
using TMPro;
using UnityEngine;
using VContainer;

public class RefreshDailyButton : ButtonClickHandler
{
    [SerializeField] private TMP_Text _remainingText;
    private IADVServise _aDVServise;
    private IShopService _shopService;
    private GameConfig _gameConfig;

    [Inject]
    public void Construct (IADVServise aDVServise, IShopService shopService, IResourceLoader resourceLoader)
    {
        _aDVServise = aDVServise;
        _shopService = shopService;
        _gameConfig = resourceLoader.Load<GameConfig>();
    }

    private void OnEnable ()
    {
        if(_shopService != null)
            RefreshUI();
    }

    protected override void OnClick ()
    {
        base.OnClick();

        if (_shopService.CanRefreshForAd() == false)
            return;

        if (_aDVServise.CanShowRewardADV(AdvId.DailyRefresh) == false)
            return;

        _aDVServise.TryShowRewardADV(AdvId.DailyRefresh, () =>
        {
            if (_shopService.TryRefreshForAd())
                RefreshUI();
        });
    }

    private void RefreshUI ()
    {
        if (_remainingText != null)
            _remainingText.text = $"{_shopService.GetRemainingAdRefreshes()}/{_gameConfig.MaxAdRefreshesPerDay}";

        Button.interactable = _shopService.CanRefreshForAd();
    }
}
