using System;
using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using VContainer;

public class LeadBoots : EffectBehaviour
{
    private readonly LeadBootsConfig _config;
    private IEntityRepository _entityRepository;
    private IPlayerProvider _playerProvider;

    private PlayerMover _playerMover;
    private Shooter _shooter;
    private Dictionary<Stat, float> _stats = new();

    public LeadBoots (LeadBootsConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (IPlayerProvider playerProvider, IEntityRepository entityRepository)
    {
        _entityRepository = entityRepository;
        _playerProvider = playerProvider;
    }

    private void OnStartShoot ()
    {
        foreach (var ball in _entityRepository.GetPlayerBalls())
            ApplyDamageBonus(ball);

        _playerMover.BlockSideMove(true);
    }

    private void OnStopShoot ()
    {
        RemoveDamageBonus();
        _playerMover.BlockSideMove(false);
    }
    private void OnBallAdded (Ball ball)
    {
        ApplyDamageBonus(ball);
    }

    private void ApplyDamageBonus(Ball ball)
    {
        StatHolder statHolder = _entityRepository.GetStatHolder(ball);
        statHolder.TryGetStat(out Stat damage, StatType.Damage);
        float damageBonus = damage.CurrentValue * _config.GetDamageBonusPercent(Level);
        damage.AddCurrentValue(damageBonus);
        _stats[damage] = damageBonus;
    }

    private void RemoveDamageBonus ()
    {
        foreach (var stat in _stats.Keys)
        {
            if (stat != null)
            {
                stat.ReduceCurrentValue(_stats[stat]);
            }
        }

        _stats.Clear();
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        ComponentContainer container = _entityRepository.GetContainer(_playerProvider.Player);
        _playerMover = container.Get<PlayerMover>();
        _shooter = container.Get<Shooter>();

        if (_shooter == null && _playerMover == null)
            return new DisposableObject(() => { });

        _shooter.StartShooted += OnStartShoot;
        _shooter.StopShooted += OnStopShoot;
        _shooter.Shooted += OnBallAdded;

        return new DisposableObject(() =>
        {
            _shooter.StartShooted -= OnStartShoot;
            _shooter.StopShooted -= OnStopShoot;
            RemoveDamageBonus();
        });
    }
}