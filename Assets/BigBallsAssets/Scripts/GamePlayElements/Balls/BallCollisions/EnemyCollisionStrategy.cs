using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class EnemyCollisionStrategy : ICollisionStrategy
{
    private IEntityRepository _entityRepository;
    private IDamageService _damageService;

    [Inject]
    public void Construct(IEntityRepository entityRepository, IDamageService damageService)
    {
        _entityRepository = entityRepository;
        _damageService = damageService;

    }

    public bool HandleCollision(Ball ball, Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Shield>(out _))
        {
            return false;
        }

        if (collision.gameObject.TryGetComponent(out Enemy enemy))
        {
            if (enemy == null)
                return false;

            OnHit(enemy, ball);
        }
        else if (collision.gameObject.TryGetComponent(out EnemyPart component))
        {
            if (component.Enemy == null)
                return false;

            OnHit(component.Enemy, ball);
        }
        else if (collision.gameObject.TryGetComponent(out SunOrb sunOrb))
        {
            if (sunOrb == null)
                return false;

            OnHit(sunOrb, ball);
        }
        else if (collision.gameObject.TryGetComponent(out InfernalColumn column))
        {
            if (column == null)
                return false;

            OnHit(column, ball);
        }

        return false;
    }

    private void OnHit(IEntity entity, Ball ball)
    {
        StatHolder statHolder = _entityRepository.GetStatHolder(ball);

        if (statHolder.TryGetStat(out Stat stat, StatType.Damage))
        {
            float finalDamage = _damageService.ApplyDamage(ball, entity, stat.CurrentValue, ball.Config.DamageColor);
            //Debug.Log($"{entity} {finalDamage}");
            ball.CalculateDamage(finalDamage);
        }

        ball.SetCanReturnToBag(true);
        ball.EventHandler.HitEntity(entity);

        if (entity is Enemy enemy && enemy.EnemyHitedAnimation != null)
        {
            enemy.EnemyHitedAnimation.OnHit(ball);
        }

        ball.EventHandler.Hit();
    }

    public void HandleTrigger(Ball ball, Collider other)
    {
        if (other.TryGetComponent<Shield>(out _))
            return;

        if (other.TryGetComponent(out Enemy enemy))
        {
            OnHit(enemy, ball);
        }
        else if (other.TryGetComponent(out EnemyPart part))
        {
            if (part.Enemy != null)
                OnHit(part.Enemy, ball);
        }
        else if (other.TryGetComponent(out SunOrb sunOrb))
        {
            OnHit(sunOrb, ball);
        }
        else if (other.TryGetComponent(out InfernalColumn column))
        {
            OnHit(column, ball);
        }
    }
}
