using BigBalls.GameplayObjects;
using BigBalls.Services;
using System;
using VContainer;

public class RustySkates : EffectBehaviour
{
    private RustySkatesConfig _config;
    private IPlayerProvider _playerProvider;
    private IEntityRepository _entityRepository;
    private IMover _mover;

    private InertiaModifier _inertiaModifier;

    public RustySkates(RustySkatesConfig config, int level) : base(config, level)
    {
        _config = config;
    }

    [Inject]
    public void Construct(IPlayerProvider playerProvider, IEntityRepository entityRepository)
    {
        _playerProvider = playerProvider;
        _entityRepository = entityRepository;
    }

    protected override IDisposable SubscribeInternal(IEntity host)
    {
        StatHolder statHolder = _entityRepository.GetStatHolder(_playerProvider.Player);
        statHolder.TryGetStat(out Stat moveSpeed, StatType.MoveSpeed);
        float speedToAdd = moveSpeed.CurrentValue * _config.GetSpeedMyltypier(Level);
        moveSpeed.AddCurrentValue(speedToAdd);

        _mover = _entityRepository.GetContainer(_playerProvider.Player).Get<IMover>() as MoverPhythics;

        if (_mover == null)
            return new DisposableObject(() => { });

        _inertiaModifier = new InertiaModifier(_config.SlideDuration);
        _mover.AddModifier(_inertiaModifier);

        return new DisposableObject(() =>
        {
            moveSpeed.ReduceCurrentValue(speedToAdd);
            _mover.RemoveModifier(_inertiaModifier);
        });
    }

    protected override void OnUnsubscribe(IEntity host = null)
    {
        if (_mover == null)
            return;

        if (_inertiaModifier != null)
            _mover.RemoveModifier(_inertiaModifier);
    }
}