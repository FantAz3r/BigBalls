using BigBalls.Saves;
using System;
using UnityEngine;

public class GlobalWallet
{
    private ISaveService _saveService;
    private GameProgress _gameProgress;
    public int Coins { get; private set; }

    public GlobalWallet (ISaveService saveService)
    {
        _saveService = saveService;
    }

    public event Action OnValueChange;
    public event Action Rejected;
    public event Action<int> Changed;


    public void LoadMoney()
    {
        _gameProgress = _saveService.GameProgress;
        Coins = _gameProgress.Coins;
        OnValueChange?.Invoke();
        Changed?.Invoke(Coins);
    }

    public bool CanSpendCoins(int cost) => cost <= Coins;
    public bool TrySpendCoins (int cost)
    {
        if (CanSpendCoins(cost))
        {
            Coins -= cost;
            OnValueChange?.Invoke();
            Changed?.Invoke(Coins);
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
        OnValueChange?.Invoke();
        Changed?.Invoke(Coins);
    }
}