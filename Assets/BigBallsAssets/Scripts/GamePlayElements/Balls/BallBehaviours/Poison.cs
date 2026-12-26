using System;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using VContainer;

public class Poison : EffectBehaviour
{
    private readonly PoisonConfig _config;
    private DebuffService _debuffService;

    public Poison (PoisonConfig config, int level) : base(config, level) => _config = config;

    [Inject]
    public void Construct (DebuffService debuffService) => _debuffService = debuffService;

    private void OnHit (IEntity entity)
    {
        if (Host is not Ball ball)
            return;

        _debuffService.ApplyDamageOverTime(
            EffectType.Poison,
            entity,
            _config.GetPoisonDPS(Level),
            _config.PoisonDuration,
            _config.Color,
            result =>
            {
                ball.CalculateDamage(result.Damage);
            });
    }

    protected override IDisposable SubscribeInternal (IEntity host)
    {
        host.EventHandler.HitedEntity += OnHit;
        return new DisposableObject(() => host.EventHandler.HitedEntity -= OnHit);
    }
}
