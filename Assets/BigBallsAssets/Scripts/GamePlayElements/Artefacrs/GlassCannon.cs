using System;
using System.Collections;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

public class GlassCannon : EffectBehaviour
{
    private readonly GlassCannonConfig _config;
    private IEntityRepository _entityRepository;
    private ICoroutineRunner _coroutineRunner;
    private IParticleFactory _particleFactory;
    private SoundSpawner _soundSpawner;
    private WaitForSeconds _respawnDelay;

    private Ball _ball;
    private Stat _damage;
    private float _addDamage;
    private bool _damageApplied;
    private bool _isBroken;

    public GlassCannon (GlassCannonConfig config, int level) : base(config, level)
    {
        _config = config;
        _respawnDelay = new WaitForSeconds(_config.RespawnDelay);
    }

    [Inject]
    public void Construct (
        IEntityRepository entityRepository,
        ICoroutineRunner coroutineRunner,
        IParticleFactory particleFactory,
        SoundSpawner soundSpawner)
    {
        _entityRepository = entityRepository;
        _coroutineRunner = coroutineRunner;
        _particleFactory = particleFactory;
        _soundSpawner = soundSpawner;
    }

    private void Break ()
    {
        if (_isBroken || _ball == null)
            return;

        _isBroken = true;

        if (_config.BreakSound.Clip != null)
            _soundSpawner.Spawn(_config.BreakSound);

        if (_config.BreakParticle != null)
            _particleFactory.Create(_config.BreakParticle, _ball.Transform.position);

        _ball.Disable();
        _coroutineRunner.StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine ()
    {
        yield return _respawnDelay;
        _isBroken = false;
        _ball.EventHandler.Return(_ball);
    }

    private void ApplyDamageBonus ()
    {
        if (_damage == null || _damageApplied)
            return;

        float percent = _config.GetDamageBonusPercent(Level);
        _addDamage = _damage.CurrentValue * percent;
        _damage.AddCurrentValue(_addDamage);
        _damageApplied = true;
    }

    private void RemoveDamageBonus ()
    {
        if (_damage == null || _damageApplied == false)
            return;

        _damage.ReduceCurrentValue(_addDamage);
        _addDamage = 0f;
        _damageApplied = false;
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        if (host is not Ball ball)
            return new DisposableObject(() => { });

        _ball = ball;
        _isBroken = false;

        StatHolder statHolder = _entityRepository.GetStatHolder(host);
        if (statHolder.TryGetStat(out Stat damageStat, StatType.Damage))
            _damage = damageStat;

        ApplyDamageBonus();

        host.EventHandler.Reflected += OnReflect;

        return new DisposableObject(() =>
        {
            host.EventHandler.Reflected -= OnReflect;
            RemoveDamageBonus();
        });
    }

    private void OnReflect (IEntity _)
    {
        if (_isBroken || _ball == null)
            return;

        float chance = _config.GetBreakChancePercent(Level);

        if (Random.value < chance)
            Break();
    }
}