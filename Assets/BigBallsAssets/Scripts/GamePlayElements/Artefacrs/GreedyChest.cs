using System;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using VContainer;

public class GreedyChest : EffectBehaviour, ILootModifier
{
    private readonly GreedyChestConfig _config;
    private ILootModifierService _lootModifierService;
    private IPlayerProvider _playerProvider;
    private ILootMediator _lootMediator;
    private IDamageService _damageService;

    public float ValueMultiplier => _config.GetLootBonusPercent(Level) + 1;

    public GreedyChest (GreedyChestConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (
        ILootModifierService lootModifierService,
        IPlayerProvider playerProvider,
        ILootMediator lootMediator,
        IDamageService damageService)
    {
        _lootModifierService = lootModifierService;
        _playerProvider = playerProvider;
        _damageService = damageService;
        _lootMediator = lootMediator;
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        _lootModifierService.Register(this);
        _lootMediator.Collected += OnCollect;

        return new DisposableObject(() =>
        {
            _lootMediator.Collected -= OnCollect;
            _lootModifierService.Unregister(this);
        });
    }

    protected override void OnUnsubscribe (IEntity host)
    {
        _lootModifierService?.Unregister(this);
    }

    private void OnCollect ()
    {
        if (_playerProvider.Player)
            _damageService.ApplySelfDamage(_playerProvider.Player, _config.HealthCostPerPickup);
    }
}