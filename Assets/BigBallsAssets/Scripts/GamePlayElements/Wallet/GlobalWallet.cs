using BigBalls.Saves;
using System;
using UnityEngine;

public class GlobalWallet
{
    private ISaveService _saveService;
    private GameProgress _gameProgress;
    public float Coins { get; private set; }

    public GlobalWallet (ISaveService saveService)
    {
        _saveService = saveService;
        _gameProgress = _saveService.GameProgress;
        Coins = _gameProgress.Coins;
        View();
    }

    public event Action OnValueChange;
    public event Action Rejected;
    public event Action<float> Changed;


    public void View()
    {
        OnValueChange?.Invoke();
        Changed?.Invoke(Coins);
    }

    public bool CanSpendCoins(float cost) => cost <= Coins;
    public bool TrySpendCoins (float cost)
    {
        if (CanSpendCoins(cost))
        {
            Coins -= cost;
            View();
            return true;
        }

        Rejected?.Invoke();
        return false;
    }

    public void AddCoins(int coin)
    {
        Coins += coin;
        _saveService.GameProgress.Coins = Coins;
        _saveService.Save();
        View();
    }
}