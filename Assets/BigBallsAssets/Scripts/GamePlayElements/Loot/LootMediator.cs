using System;
using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;

public class LootMediator : ILootMediator, ILootModifierService
{
    private readonly IPlayerExperience _playerExperience;
    private readonly IEntityRepository _entityRepository;
    private readonly IWindowService _windowService;
    private IWalletModel _walletModel;
    private IPlayerProvider _playerProvider;

    private readonly List<ILootModifier> _modifiers = new();

    public LootMediator (IWalletModel walletModel, IPlayerProvider playerProvider, IPlayerExperience playerExperience, IEntityRepository entityRepository, IWindowService windowService)
    {
        _walletModel = walletModel;
        _playerProvider = playerProvider;
        _playerExperience = playerExperience;
        _entityRepository = entityRepository;
        _windowService = windowService;
    }

    public event Action Collected;

    public float GetValueMultiplier ()
    {
        float multiplier = 1f;

        foreach (var modifier in _modifiers)
        {
            multiplier *= modifier.ValueMultiplier;
        }

        return multiplier;
    }

    public void RegisterLoot (Loot loot)
    {
        float multiplier = GetValueMultiplier();
        int value = Mathf.RoundToInt(loot.Value * multiplier);
        Collected?.Invoke();

        switch (loot.Type)
        {
            case LootType.Coin:
                _walletModel.AddCoins(value);
                break;

            case LootType.HealthPotion:
                StatHolder statHolder = _entityRepository.GetStatHolder(_playerProvider.Player);
                statHolder[StatType.Health].AddCurrentValue(value);
                break;

            case LootType.Experience:
                _playerExperience.AddExperience(value);
                break;

            case LootType.Ball:
                _windowService.Open<SplitingPanel>();
                break;
        }
    }

    public void Register (ILootModifier modifier)
    {
        if (modifier != null && !_modifiers.Contains(modifier))
            _modifiers.Add(modifier);
    }

    public void Unregister (ILootModifier modifier)
    {
        if (modifier != null)
            _modifiers.Remove(modifier);
    }
}
