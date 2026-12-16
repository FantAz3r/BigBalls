public class InfernalFireballState : BossStateBase
{
    private readonly InfernalBoss _boss;

    public InfernalFireballState(InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    protected override void OnEnter()
    {
        if (_boss.Shooter == null)
        {
            StateMachine.ChangeState<InfernalIdleState>();
            return;
        }

        _boss.Shooter.StartShoot();
    }

    protected override void OnTick(float dt) { }

    protected override void OnComplete()
    {
        StateMachine.ChangeState<InfernalIdleState>();
    }

    protected override void OnExit()
    {
        _boss.Shooter?.StopShoot();
    }
}