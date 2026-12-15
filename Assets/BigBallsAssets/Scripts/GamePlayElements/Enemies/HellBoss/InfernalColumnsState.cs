using System.Collections.Generic;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class InfernalColumnsState : BossStateBase
{
    private readonly InfernalBoss _boss;
    private IPoolService _poolService;
    private IEntityRepository _entityRepository;
    private IIdentifierService _identifierService;

    public InfernalColumnsState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct (
        IPoolService poolService,
        IDamageService damageService,
        IIdentifierService identifierService,
        IEntityRepository entityRepository)
    {
        _poolService = poolService;
        _identifierService = identifierService;
        _entityRepository = entityRepository;
    }

    protected override void OnEnter ()
    {
        if (_boss.CanSpawnColumns == false)
        {
            StateMachine.ChangeState<InfernalIdleState>();
            return;
        }

        _boss.EnemyAnimator.Spell(SpawnColumns);
    }

    private void SpawnColumns ()
    {
        var cfg = _boss.BossConfig;
        _boss.SetColumnsActive(true);

        int count = Mathf.Max(3, cfg.ColumnsCount);
        float angleStep = 360f / count;
        float baseAngle = Random.Range(0f, 360f);

        for (int i = 0; i < count; i++)
        {
            float angle = baseAngle + angleStep * i;
            Vector3 dir = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;
            Vector3 landPoint = _boss.transform.position + cfg.ColumOffset + dir * cfg.ColumnsRadius;
            landPoint.y = 0f;

            InfernalColumn column = _poolService.Get(cfg.ColumnPrefab, landPoint + Vector3.up * cfg.ColumnsStartHeight, Quaternion.identity);

            if (column == null)
                continue;

            StatHolder statHolder = new StatHolder(column, EntityType.Enemy, cfg);
            statHolder.InitStats();
            _entityRepository.Add(column, statHolder, new ComponentContainer());

            if (statHolder.TryGetStat(out Stat hp, StatType.Health))
            {
                hp.SelfReduceCurrentValue(hp.MaxValue);
                hp.AddCurrentValue(cfg.ColumnHealth);
            }

            HealthHandler<InfernalColumn> handler = new HealthHandler<InfernalColumn>(hp, new List<ISubscribable>(), column);
            handler.Subscribe();

            column.Init(_identifierService.ID, _boss, statHolder, landPoint, cfg.ColumnsStartHeight,
                        cfg.ColumnsFallDelay, cfg.ColumnsFallTime,
                        cfg.ColumnsFallDamage, cfg.ColumnsFallRadius, cfg.ColumnsFallDamageMask,
                        cfg.ColumnHealPerSec, cfg.ColumnLifetime, handler);

            column.EventHandler.Died += OnColumnDied;

            _boss.RegisterColumn(column);
        }
    }

    private void OnColumnDied (IEntity entity)
    {
        if (entity is not InfernalColumn column)
            return;

        column.EventHandler.Died -= OnColumnDied;

        if (column.HealthHandler != null)
            column.HealthHandler.Unsubscribe();

        column.EventHandler.Suisided -= OnColumnDied;

        _entityRepository.Remove(column);
        _boss.UnregisterColumn(column);

        _poolService.Release(column);
    }

    protected override void OnTick (float dt) { }

    protected override void OnComplete ()
    {
        StateMachine.ChangeState<InfernalIdleState>();
    }

    protected override void OnExit () { }
}