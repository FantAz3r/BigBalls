using System;
using BigBalls.GameplayObjects;
using VContainer;

public class RustySkates : EffectBehaviour
{
    private RustySkatesConfig _config;
    private IEntityRepository _entityRepository;
    private IMover _mover;
    private float _speedToAdd;
    private Stat _moveSpeed;
    private InertiaModifier _inertiaModifier;
    private Player _player;

    public RustySkates (RustySkatesConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct (IEntityRepository entityRepository)
    {
        _entityRepository = entityRepository;
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        if (host is not Player player)
            return new DisposableObject(() => { });

        _player = player;
        SetMoveSpeed(player);

        ComponentContainer container = _entityRepository.GetContainer(player);
        _mover = container.Get<MoverPhythics>();
        if (_mover == null || _moveSpeed == null)
            return new DisposableObject(() => { });

        _inertiaModifier = new InertiaModifier(_config.SlideDuration);
        _mover.AddModifier(_inertiaModifier);

        return new DisposableObject(() =>
        {
            _moveSpeed.ReduceCurrentValue(_speedToAdd);
            _mover.RemoveModifier(_inertiaModifier);
        });
    }

    public override void OnUpgrade (int level)
    {
        if (_player != null)
        {
            _moveSpeed.ReduceCurrentValue(_speedToAdd);
            base.OnUpgrade(level);
            SetMoveSpeed(_player);
        }
    }

    protected override void OnUnsubscribe (IEntity host = null)
    {
        if (_mover == null)
            return;

        if (_moveSpeed != null)
            _moveSpeed.ReduceCurrentValue(_speedToAdd);

        if (_inertiaModifier != null)
            _mover.RemoveModifier(_inertiaModifier);
    }

    private void SetMoveSpeed (Player player)
    {
        StatHolder statHolder = player.StatHolder;
        statHolder.TryGetStat(out Stat moveSpeed, StatType.MoveSpeed);
        _moveSpeed = moveSpeed;

        _speedToAdd = _moveSpeed.CurrentValue * _config.GetSpeedMyltypier(Level);
        _moveSpeed.AddCurrentValue(_speedToAdd);
    }
}