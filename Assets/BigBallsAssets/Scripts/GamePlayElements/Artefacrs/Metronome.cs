using System;
using System.Collections;
using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class Metronome : EffectBehaviour
{
    private readonly MetronomeConfig _config;
    private IEntityRepository _entityRepository;
    private IPlayerProvider _playerProvider;
    private ICoroutineRunner _coroutineRunner;
    private Coroutine _coroutine;
    private Shooter _shooter;
    private Stat _attackSpeed;

    private readonly HashSet<Ball> _subscribedBalls = new();
    private float _stackTimer;
    private float _baseDelay;
    private int _stacks;
    private float _appliedBonus;
    private bool _canStack = true;

    public Metronome (MetronomeConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (
        IEntityRepository entityRepository,
        IPlayerProvider playerProvider,
        ICoroutineRunner coroutineRunner)
    {
        _entityRepository = entityRepository;
        _playerProvider = playerProvider;
        _coroutineRunner = coroutineRunner;
    }

    private void AddStack ()
    {
        if (_stacks >= _config.MaxStacks)
            return;

        _stacks++;
        ApplyBonus();
    }

    private void ResetStacks ()
    {
        if (_stacks == 0)
            return;

        _stacks = 0;
        RemoveBonus();
        _stackTimer = 0f;
    }

    private void ApplyBonus ()
    {
        if (_attackSpeed == null)
            return;

        RemoveBonus();

        float percent = _config.GetAttackSpeedBonusPercent(Level) * _stacks;
        _appliedBonus = _attackSpeed.CurrentValue * percent;
        _attackSpeed.AddCurrentValue(_appliedBonus);
    }

    private void RemoveBonus ()
    {
        if (_attackSpeed == null || _appliedBonus == 0f)
            return;

        _attackSpeed.ReduceCurrentValue(_appliedBonus);
        _appliedBonus = 0f;
    }

    private void OnShooted (Ball ball)
    {
        if (ball == null || _subscribedBalls.Add(ball) == false)
            return;

        ball.EventHandler.HitedEntity += OnAnyBallHit;
        ball.EventHandler.Returned += UnsubscribeBall;
    }

    private void UnsubscribeBall (IEntity entity)
    {
        if (entity is not Ball ball)
            return;

        if (ball == null || !_subscribedBalls.Remove(ball))
            return;

        ball.EventHandler.HitedEntity -= OnAnyBallHit;
    }

    private void OnAnyBallHit (IEntity _)
    {
        ResetStacks();
    }

    private IEnumerator StackRoutine ()
    {
        while (_canStack)
        {
            if (_stacks >= _config.MaxStacks)
            {
                yield return null;
                continue;
            }

            _stackTimer += Time.deltaTime;

            if (_stackTimer >= _config.GetStackInterval(Level))
            {
                _stackTimer = 0f;
                AddStack();
            }

            yield return null;
        }
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        ComponentContainer container = _entityRepository.GetContainer(_playerProvider.Player);
        _shooter = container.Get<Shooter>();

        if (_shooter == null)
            return new DisposableObject(() => { });

        StatHolder statHolder = _entityRepository.GetStatHolder(_playerProvider.Player);
        if (statHolder != null && statHolder.TryGetStat(out Stat attackSpeed, StatType.AttackSpeed))
        {
            _attackSpeed = attackSpeed;
            _baseDelay = attackSpeed.CurrentValue;
        }

        _stacks = 0;
        _stackTimer = 0f;
        _appliedBonus = 0f;

        _shooter.Shooted += OnShooted;
        _coroutine = _coroutineRunner.StartCoroutine(StackRoutine());

        return new DisposableObject(() =>
        {
            _shooter.Shooted -= OnShooted;

            if (_coroutine != null)
                _coroutineRunner.StopCoroutine(_coroutine);

        });
    }
}