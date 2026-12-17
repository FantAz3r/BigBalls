using BigBalls.Localization;
using BigBalls.Services;
using BigBalls.UI;
using TMPro;
using UnityEngine;
using VContainer;

public class BoosterBuyButton : ButtonClickHandler
{
    [SerializeField] private int _multiplier = 3;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private GameObject _boughtBadge;
    [SerializeField] private GameObject _lockedOverlay;

    private IBoosterService _booster;
    private GameConfig _config;
    private GlobalWallet _wallet;

    [Inject]
    public void Construct (IBoosterService booster, IResourceLoader loader, GlobalWallet wallet)
    {
        _booster = booster;
        _config = loader.Load<GameConfig>();
        _wallet = wallet;

        _booster.BoosterActivated += OnBoosterChanged;
        _booster.BoosterExpired += OnBoosterChanged;
        _wallet.Changed += OnWalletChanged;

        Refresh();
    }

    private void OnDestroy ()
    {
        if (_booster != null)
        {
            _booster.BoosterActivated -= OnBoosterChanged;
            _booster.BoosterExpired -= OnBoosterChanged;
        }

        if (_wallet != null)
            _wallet.Changed -= OnWalletChanged;
    }

    private void OnBoosterChanged (int m)
    {
        if (m == _multiplier)
            Refresh();
    }
    private void OnWalletChanged (float _) => Refresh();

    protected override void OnClick ()
    {
        if (_booster.IsPermanentUnlocked(_multiplier)) return;

        int cost = _multiplier == 2 ? _config.X2Price : _config.X3Price;

        if (_booster.TryBuyPermanent(_multiplier, cost))
            Refresh();
    }

    private void Refresh ()
    {
        bool bought = _booster.IsPermanentUnlocked(_multiplier);
        int cost = _multiplier == 2 ? _config.X2Price : _config.X3Price;

        if (_boughtBadge)
            _boughtBadge.SetActive(bought);

        if (_lockedOverlay)
            _lockedOverlay.SetActive(bought);

        if (_priceText)
        {
            _priceText.text = bought ? $"{TextLocalizator.Purchased}" : $"{cost}$";
            _priceText.color = (!bought && _wallet.Coins < cost) ? Color.red : Color.yellow;
        }

        if (TryGetComponent<UnityEngine.UI.Button>(out var b) && b != null)
        {
            b.interactable = !bought && _wallet.Coins >= cost;
        }
    }
}