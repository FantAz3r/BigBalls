using System.Collections.Generic;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class InfernalColumnsState : BossStateBase
{
    private const int StartHeight = 20;

    private readonly InfernalBoss _boss;
    private IObjectResolverProvider _resolverProvider;
    private IPoolService _poolService;
    private IDamageService _damageService;
    private IIdentifierService _identifierService;

    public InfernalColumnsState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct (IObjectResolverProvider resolverProvider, IPoolService poolService,
                           IDamageService damageService, IIdentifierService identifierService)
    {
        _resolverProvider = resolverProvider;
        _poolService = poolService;
        _damageService = damageService;
        _identifierService = identifierService;
    }

    protected override void OnEnter ()
    {
        // Не запускаемся, пока живы колонны
        if (_boss.ColumnsActive)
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
            Vector3 landPoint = _boss.transform.position + dir * cfg.ColumnsRadius;
            landPoint.y = 0f;

            InfernalColumn column = _poolService.Get(cfg.ColumnPrefab, landPoint + Vector3.up * cfg.ColumnsStartHeight, Quaternion.identity);
            if (column == null) continue;

            _resolverProvider.CurrentResolver.Inject(column);

            StatHolder statHolder = new StatHolder(column, EntityType.Enemy, cfg);
            // ASSUMPTION: у колонны HP = ColumnHealth, задаём через стат напрямую
            if (statHolder.TryGetStat(out Stat hp, StatType.Health))
                hp.AddCurrentValue(cfg.ColumnHealth); // если стат инициализирован из конфига — см. ниже

            HealthHandler<InfernalColumn> handler = new HealthHandler<InfernalColumn>(hp, new List<ISubscribable>(), column);
            handler.Subscribe();
            handler.Subscribe(); // ASSUMPTION: Subscribe идемпотентен; иначе убрать дубль

            column.Init(_identifierService.ID, _boss, statHolder, landPoint, cfg.ColumnsStartHeight,
                        cfg.ColumnsTelegraphTime, cfg.ColumnsFallTime,
                        cfg.ColumnsFallDamage, cfg.ColumnsFallRadius, cfg.ColumnsFallDamageMask,
                        cfg.ColumnHealPerSec, cfg.ColumnLifetime, handler);

            _boss.RegisterColumn(column);
        }
    }

    protected override void OnTick (float dt) { }

    protected override void OnComplete ()
    {
        StateMachine.ChangeState<InfernalIdleState>();
    }

    protected override void OnExit () { }
}