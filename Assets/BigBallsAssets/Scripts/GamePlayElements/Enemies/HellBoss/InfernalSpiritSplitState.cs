using System.Collections;
using System.Collections.Generic;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class InfernalSpiritSplitState : BossStateBase
{
    private readonly InfernalBoss _boss;

    private ICoroutineRunner _coroutineRunner;
    private IBallFactory _ballFactory;

    private readonly List<Ball> _spirits = new();
    private float _spiritMaxHp;
    private Coroutine _gatherRoutine;

    public InfernalSpiritSplitState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct (
        IBallFactory ballFactory,
        ICoroutineRunner runner)
    {
        _ballFactory = ballFactory;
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

        _boss.SplitParticle.Play();
        var cfg = _boss.BossConfig;

        if (_boss.StatHolder.TryGetStat(out Stat bossHp, StatType.Health) == false)
        {
            StateMachine.ChangeState<InfernalIdleState>();
            return;
        }

        _spiritMaxHp = cfg.SpiritPrefab.Config.GetEntityStat(StatType.Health).MaxValue;

        if (_spiritMaxHp <= 0f)
        {
            StateMachine.ChangeState<InfernalIdleState>();
            return;
        }

        int count = Mathf.Max(1, Mathf.RoundToInt(bossHp.CurrentValue / _spiritMaxHp));

        if (cfg.MaxSpirits > 0)
            count = Mathf.Min(count, cfg.MaxSpirits);

        _boss.Mesh.enabled = false;
        _boss.Collider.enabled = false;

        var strategies = CreateCollisonStrategy();

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = _boss.transform.position;
            pos.y = 0f;

            Ball spirit = SpawnSpirit(pos, strategies);

            if (spirit == null)
                continue;

            _spirits.Add(spirit);
        }

        _gatherRoutine = _coroutineRunner.StartCoroutine(GatherAfterDelay(cfg.SpiritRunDuration));
    }

    private Ball SpawnSpirit (Vector3 pos, List<ICollisionStrategy> strategies)
    {
        var cfg = _boss.BossConfig;

        Ball spirit = _ballFactory.Create(
            cfg.SpiritPrefab.Config,
            EntityType.Enemy,
            _boss.transform,
            strategies,
            Quaternion.identity);

        if (spirit == null)
            return null;

        float angle = Random.Range(0f, 360f);
        Vector3 dir = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;

        spirit.Mover.SetDirection(new Vector2(dir.x, dir.z));
        spirit.transform.rotation.SetLookRotation(dir);
        spirit.transform.position = new Vector3(spirit.transform.position.x, 0.5f, spirit.transform.position.z);
        spirit.EventHandler.Died += OnSpiritDied;
        spirit.EventHandler.Returned += OnSpiritReturn;

        return spirit;
    }

    private IEnumerator GatherAfterDelay (float delay)
    {
        yield return new WaitForSeconds(delay);

        _boss.EffectViewer.EnableEffect(EffectType.Burn, 5);

        foreach (var spirit in _spirits)
        {
            if (spirit == null)
                continue;

            spirit.Mover.SetTarget(_boss.transform);
            spirit.transform.rotation.SetLookRotation(_boss.transform.position);
        }

        yield return new WaitForSeconds(5);

        OnGatherComplete();
    }

    private void OnGatherComplete ()
    {
        _boss.Mesh.enabled = true;
        _boss.Collider.enabled = true;

        int aliveSpirits = 0;

        foreach (var s in _spirits)
            if (s != null)
                aliveSpirits++;

        float newHp = aliveSpirits * _spiritMaxHp;

        if (_boss.StatHolder.TryGetStat(out Stat bossHp, StatType.Health))
        {
            bossHp.AddCurrentValue(newHp);
        }

        _spirits.Clear();
        _boss.SetSpiritPhaseActive(false);
        StateMachine.ChangeState<InfernalIdleState>();
    }

    private void OnSpiritReturn(IEntity entity)
    {
        if (entity is not Ball ball)
            return;

        ball.EventHandler.Returned -= OnSpiritReturn;
        _spirits.Remove(ball);
    }

    private void OnSpiritDied (IEntity entity)
    {
        if (entity is not Ball ball)
            return;

        ball.EventHandler.Died -= OnSpiritDied;
        _spirits.Remove(ball);

        if (_boss.StatHolder.TryGetStat(out Stat bossHp, StatType.Health))
            bossHp.SelfReduceCurrentValue(_spiritMaxHp);
    }

    private List<ICollisionStrategy> CreateCollisonStrategy ()
    {
        return new List<ICollisionStrategy>
        {
            new ReflectCollisionStrategy(),
            new HitPlayerStrategy(),
        };
    }

    protected override void OnTick (float dt) { }

    protected override void OnComplete () { }
}