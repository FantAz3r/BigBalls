using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class BallCollisionStrategy : ICollisionStrategy
{
    private IDamageService _damageService;
    private IEntityRepository _entityRepository;

    [Inject]
    public void Construct(IDamageService damageService, IEntityRepository entityRepository)
    {
        _damageService = damageService;
        _entityRepository = entityRepository;
    }

    public bool HandleCollision (Ball ball, Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Ball otherBall))
        {
            if (otherBall.gameObject.layer == ball.gameObject.layer)
            {
                return false;
            }

            ball.EventHandler.HitEntity(otherBall);
            HitBall(otherBall, ball);
            ball.EventHandler.Return(ball);
            return true;
        }

        return false;
    }

    public void HandleTrigger (Ball ball, Collider other)
    {
        if (other.TryGetComponent(out Ball otherBall))
        {
            ball.EventHandler.HitEntity(otherBall);
            ball.EventHandler.Return(ball);
        }
    }

    private void HitBall(Ball otherBall, Ball self)
    {
        StatHolder statHolder = _entityRepository.GetStatHolder(self);
        statHolder.TryGetStat(out Stat stat, StatType.Damage);
        _damageService.ApplyDamage(otherBall, stat.CurrentValue);
    }
}
