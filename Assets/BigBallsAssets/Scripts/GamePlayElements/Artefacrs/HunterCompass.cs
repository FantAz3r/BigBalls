using System;
using System.Collections;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class HunterCompass : EffectBehaviour
{
    private const float NoEnemiesSearchTime = 0.33f;
    private const float FallbackSearchRange = 999f;

    private HunterCompassConfig _config;
    private ISpatialService _spatialService;
    private ICoroutineRunner _coroutineRunner;

    private Ball _ball;
    private Coroutine _routine;
    private float _idleTimer;
    private int _triggersLeft;

    public HunterCompass (HunterCompassConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (ISpatialService spatialService, ICoroutineRunner coroutineRunner)
    {
        _spatialService = spatialService;
        _coroutineRunner = coroutineRunner;
    }

    private void OnHitEntity (IEntity _) => _idleTimer = 0f;

    private IEnumerator IdleRoutine ()
    {
        while (_triggersLeft > 0)
        {
            if (_ball == null)
            {
                yield return null;
                continue;
            }

            _idleTimer += Time.deltaTime;

            if (_idleTimer < _config.GetTimeout(Level))
            {
                yield return null;
                continue;
            }

            TryRedirect();
            yield return null;
        }
    }

    private void TryRedirect ()
    {
        var target = FindNearestEnemy();

        if (target == null)
        {
            _idleTimer = NoEnemiesSearchTime;
            return;
        }

        _triggersLeft--;
        _idleTimer = 0f;

        Vector3 direction = (target.Transform.position - _ball.transform.position).normalized;
        _ball.Mover.SetDirection(direction);
    }

    private IEntity FindNearestEnemy ()
    {
        if (_ball == null)
            return null;

        float radius = _config.SearchRadius > 0f
            ? _config.SearchRadius
            : FallbackSearchRange;

        IEntity best = null;
        float bestSqr = float.MaxValue;
        Vector3 origin = _ball.transform.position;

        foreach (var entity in _spatialService.GetEntitiesInRadius(origin, radius))
        {
            if (entity == null || entity is Ball)
                continue;

            float sqr = (entity.Transform.position - origin).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = entity;
            }
        }

        return best;
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        if (host is not Ball ball)
            return new DisposableObject(() => { });

        _ball = ball;
        _idleTimer = 0f;
        _triggersLeft = _config.GetMaxTriggers(Level);

        host.EventHandler.HitedEntity += OnHitEntity;

        _routine = _coroutineRunner.StartCoroutine(IdleRoutine());

        return new DisposableObject(() =>
        {
            host.EventHandler.HitedEntity -= OnHitEntity;
        });
    }

    protected override void OnUnsubscribe (IEntity host)
    {
        if (_routine != null)
        {
            _coroutineRunner.StopCoroutine(_routine);
            _routine = null;
        }

        _ball = null;
        _idleTimer = 0f;
        _triggersLeft = 0;
    }
}