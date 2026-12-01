using System;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class Boomerang : EffectBehaviour
{
    private BoomerangConfig _config;
    private IEntityRepository _entityRepository;
    private IPlayerProvider _playerProvider;
    private IDamageService _damageService;
    private Stat _damage;

    private bool _isReturning;
    private bool _wasGhostBeforeReturn;
    private float _addDamage;

    public Boomerang (BoomerangConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (IEntityRepository entityRepository, IDamageService damageService, IPlayerProvider playerProvider)
    {
        _entityRepository = entityRepository;
        _damageService = damageService;
        _playerProvider = playerProvider;
    }

    private void OnTopWallHit (IEntity useles)
    {
        if (Host is not Ball ball)
            return;

        _isReturning = true;

        _wasGhostBeforeReturn = ball.IsMaterial == false;
        ball.MakeGhost(true);
        var player = _playerProvider.Player;

        if (player != null)
        {
            ball.Mover.SetTarget(player.Transform);
        }

        _addDamage = _damage.CurrentValue * _config.GetDamagePercent(Level);
        _damage.AddCurrentValue(_addDamage);
    }
   
    protected override IDisposable SubscribeInternal (IEntity host)
    {
        if (host is not Ball ball)
            return new DisposableObject(() => { });

        host.EventHandler.TopWallHited += OnTopWallHit;

        StatHolder statHolder = _entityRepository.GetStatHolder(Host);
        statHolder.TryGetStat(out Stat damageStat, StatType.Damage);
        _damage = damageStat;

        return new DisposableObject(() =>
        {
            host.EventHandler.TopWallHited -= OnTopWallHit;
        });
    }

    protected override void OnUnsubscribe (IEntity host)
    {
        if (_isReturning && host is Ball ball)
        {
            ball.MakeGhost(_wasGhostBeforeReturn);
            _damage.ReduceCurrentValue(_addDamage);
        }

        _isReturning = false;
    }
}