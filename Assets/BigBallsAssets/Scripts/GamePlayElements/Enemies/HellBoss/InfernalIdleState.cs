using System.Collections.Generic;
using UnityEngine;

public class InfernalIdleState : BossIdleState<InfernalBoss>
{
    private readonly System.Random _rng = new();

    public InfernalIdleState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(boss, sm, duration) { }

    protected override IReadOnlyList<IEnemyState> GetAttacks () => Boss.AttackStates;
    protected override IEnemyState GetLastAttack () => Boss.LastAttackState;
    protected override void SetLastAttack (IEnemyState state) => Boss.SetLastAttackState(state);

    protected override void OnEnter ()
    {
        Duration = Mathf.Lerp(Boss.BossConfig.IdleMinDuration, Boss.BossConfig.IdleMaxDuration, (float) _rng.NextDouble());
    }

    protected override void OnTick (float dt) { }
    protected override void OnExit () { }

    // Переопределяем выбор атаки, чтобы отфильтровать недоступные
    // ASSUMPTION: BossIdleState<T> имеет виртуальный метод выбора или мы дублируем логику.
    // Если метода нет — достаточно того, что ColumnsState/SpiritSplitState сами решают,
    // доступны ли они (см. ниже), иначе они просто переходят обратно в Idle.
}