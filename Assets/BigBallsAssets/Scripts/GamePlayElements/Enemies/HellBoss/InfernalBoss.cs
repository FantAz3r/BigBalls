using System;
using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using UnityEngine;
using VContainer;

public class InfernalBoss : LevelBoss
{
    [field: SerializeField] public InfernalBossConfig BossConfig { get; private set; }
    [field: SerializeField] public SkinnedMeshRenderer Mesh { get; private set; }
    [field: SerializeField] public Collider Collider { get; private set; }
    [field: SerializeField] public ParticleObject SplitParticle { get; private set; }

    private IObjectResolverProvider _resolverProvider;

    public event Action Spawned;
    public EnemyStateMachine StateMachine { get; private set; }
    public IEnemyState LastAttackState { get; private set; }
    public List<IEnemyState> AttackStates { get; } = new List<IEnemyState>();

    // --- колонны ---
    public bool ColumnsActive { get; private set; }

    private readonly List<InfernalColumn> _aliveColumns = new();
    public IReadOnlyList<InfernalColumn> AliveColumns => _aliveColumns;
    private float _columnsCooldownUntil;
    private bool _columnsCooldownStarted;

    // --- фаза духов ---
    public int SpiritPhaseUses { get; private set; }
    public bool SpiritPhaseAvailable =>
        SpiritPhaseUses < BossConfig.SpiritPhaseMaxUses &&
        SpiritPhaseActive == false &&
        CurrentHpPercent <= GetNextSpiritThreshold();

    public bool SpiritPhaseActive { get; private set; }

    public float CurrentHpPercent
    {
        get
        {
            if (StatHolder == null || !StatHolder.TryGetStat(out Stat hp, StatType.Health))
                return 1f;
            return hp.MaxValue > 0f ? hp.CurrentValue / hp.MaxValue : 0f;
        }
    }

    protected override void OnDisable ()
    {
        base.OnDisable();
        StateMachine?.Stop();
    }

    [Inject]
    public void Construct (IObjectResolverProvider resolverProvider)
    {
        _resolverProvider = resolverProvider;
    }

    protected override void ChildInit ()
    {
        StateMachine = new EnemyStateMachine(_resolverProvider);

        StateMachine.Register(new InfernalIdleState(this, StateMachine, BossConfig.IdleMinDuration));

        var columns = new InfernalColumnsState(this, StateMachine, BossConfig.ColumnsCastDuration);
        StateMachine.Register(columns);
        AttackStates.Add(columns);

        var floor = new InfernalFloorCollapseState(this, StateMachine, BossConfig.FloorCastDuration);
        StateMachine.Register(floor);
        AttackStates.Add(floor);

        var spirit = new InfernalSpiritSplitState(this, StateMachine, BossConfig.SpiritCastDuration);
        StateMachine.Register(spirit);
        AttackStates.Add(spirit);

        var fireball = new InfernalFireballState(this, StateMachine, BossConfig.FireballDuration);
        StateMachine.Register(fireball);
        AttackStates.Add(fireball);

        Shooter.StopShoot();
        EnemyAnimator.BossEnter(OnSpawnEnded);
    }

    public void SetLastAttackState (IEnemyState state) => LastAttackState = state;

    // --- columns API ---
    public bool CanSpawnColumns =>
    ColumnsActive == false &&
    (_columnsCooldownStarted == false || Time.time >= _columnsCooldownUntil);

    public void SetColumnsActive (bool active) => ColumnsActive = active;

    public void RegisterColumn (InfernalColumn column)
    {
        if (!_aliveColumns.Contains(column))
            _aliveColumns.Add(column);
        column.EventHandler.Died += OnColumnDied;
    }

    public void UnregisterColumn (InfernalColumn column)
    {
        if (_aliveColumns.Remove(column))
            column.EventHandler.Died -= OnColumnDied;
    }

    private void OnColumnDied (IEntity entity)
    {
        if (entity is not InfernalColumn column)
            return;

        UnregisterColumn(column);

        if (_aliveColumns.Count == 0)
        {
            SetColumnsActive(false);
            StartColumnsCooldown();
        }
    }

    private void StartColumnsCooldown ()
    {
        _columnsCooldownStarted = true;
        _columnsCooldownUntil = Time.time + BossConfig.ColumnsCooldown; // 15f
    }

    // --- spirit phase API ---
    private float GetNextSpiritThreshold ()
    {
        // 0 -> threshold1, 1 -> threshold2
        return SpiritPhaseUses == 0 ? BossConfig.SpiritPhaseHpThreshold1 : BossConfig.SpiritPhaseHpThreshold2;
    }

    public void MarkSpiritPhaseUsed ()
    {
        SpiritPhaseUses++;
        SpiritPhaseActive = false;
    }

    public void SetSpiritPhaseActive (bool active) => SpiritPhaseActive = active;

    private void OnSpawnEnded ()
    {
        Mover.Stop();
        Spawned?.Invoke();
        StateMachine.Start<InfernalIdleState>();
    }
}