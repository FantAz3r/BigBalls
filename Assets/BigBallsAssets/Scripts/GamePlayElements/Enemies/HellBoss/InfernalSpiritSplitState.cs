using System.Collections;
using System.Collections.Generic;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class InfernalSpiritSplitState : BossStateBase
{
    private readonly InfernalBoss _boss;

    private ICoroutineRunner _coroutineRunner;
    private IObjectResolverProvider _resolverProvider;
    private IPoolService _poolService;
    private IIdentifierService _identifierService;
    private IDamageService _damageService;

    private readonly List<Ball> _spirits = new();
    private int _spawnedCount;
    private int _maxSpirits;
    private float _maxBossHp;

    public InfernalSpiritSplitState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct (
        IObjectResolverProvider resolverProvider,
        IPoolService poolService,
        IIdentifierService identifierService,
        IBallFactory ballFactory,
        IDamageService damageService,
        ICoroutineRunner runner)
    {
        _resolverProvider = resolverProvider;
        _poolService = poolService;
        _identifierService = identifierService;
        _damageService = damageService;
        _coroutineRunner = runner;
    }

    protected override void OnEnter ()
    {
        if (!_boss.SpiritPhaseAvailable)
        {
            StateMachine.ChangeState<InfernalIdleState>();
            return;
        }

        _boss.SetSpiritPhaseActive(true);
        _boss.EnemyAnimator.PlayCast(SpawnSpirits);
    }

    private void SpawnSpirits ()
    {
        var cfg = _boss.BossConfig;
        _maxSpirits = cfg.MaxSpirits;
        _boss.StatHolder.TryGetStat(out Stat hp, StatType.Health);
        _maxBossHp = hp.MaxValue;

        float hpPercent = hp.MaxValue > 0f ? hp.CurrentValue / hp.MaxValue : 1f;
        int spawnCount = Mathf.Max(1, Mathf.RoundToInt(_maxSpirits * hpPercent));
        _spawnedCount = spawnCount;

        // скрываем босса
        _boss.Mesh.enabled = false; // ASSUMPTION: скрывает меш и коллайдер

        for (int i = 0; i < spawnCount; i++)
        {
            float angle = Random.Range(0f, 360f);
            float r = Random.Range(0f, cfg.SpiritSpawnRadius);
            Vector3 offset = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward * r;
            Vector3 pos = _boss.transform.position + offset;
            pos.y = 0f;

            Ball spirit = _poolService.Get(cfg.SpiritPrefab, pos, Quaternion.identity);
            if (spirit == null)
                continue;

            _resolverProvider.CurrentResolver.Inject(spirit);

            StatHolder sh = new StatHolder(spirit, EntityType.Enemy, cfg);
            sh.InitStats();
            sh.TryGetStat(out Stat shp, StatType.Health);
            HealthHandler<Ball> handler = new HealthHandler<Ball>(shp, new List<ISubscribable>(), spirit);
            handler.Subscribe();

            //spirit.Init(_identifierService.ID, _boss, sh, handler,
            //            cfg.SpiritSpeed, cfg.SpiritAttackRange, cfg.SpiritDamage, cfg.SpiritAttackCooldown);
            //
            //spirit.SpiritDied += OnSpiritDied;
            //spirit.SpiritGathered += OnSpiritGathered;
            _spirits.Add(spirit);
        }

        // через SpiritRunDuration — все живые бегут к точке босса
        _coroutineRunner.StartCoroutine(GatherAfterDelay(cfg.SpiritRunDuration));
    }

    private IEnumerator GatherAfterDelay (float delay)
    {
        yield return new WaitForSeconds(delay);
        Vector3 target = _boss.transform.position;

        //foreach (var s in _spirits)
        //    if (s != null && s.IsAlive)
        //        s.BeginGather(target, _boss.BossConfig.SpiritGatherDuration);
    }

    private void OnSpiritDied (IEntity spirit)
    {
        if (spirit is not Ball ball)
            return;

        ball.EventHandler.Died -= OnSpiritDied;
        //ball.SpiritGathered -= OnSpiritGathered;
        _spirits.Remove(ball);
    }

    private void OnSpiritGathered (IEntity spirit)
    {
        if (spirit is not Ball ball)
            return;

        ball.EventHandler.Died -= OnSpiritDied;
        //spirit.SpiritGathered -= OnSpiritGathered;
        _spirits.Remove(ball);
    }

    protected override void OnTick (float dt)
    {
       
    }

    protected override void OnComplete ()
    {
    }
}
