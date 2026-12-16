using System;

namespace BigBalls.GameplayObjects
{
    public class EntityEventHandler : IEntityEventHandler
    {
        public event Action<IEntity> Spawned;
        public event Action Hited;
        public event Action<IEntity> HitedEntity;
        public event Action<IEntity> Died;
        public event Action<IEntity> Returned;
        public event Action<IEntity> Suisided;
        public event Action<IEntity> Reflected;
        public event Action<IEntity> Destroyed;
        public event Action<IEntity> TopWallHited;
        public event Action<IEntity, IEntity> Killed;

        public void HitEntity (IEntity entity) => HitedEntity?.Invoke(entity);
        public void Die (IEntity entity) => Died?.Invoke(entity);
        public void Return (IEntity entity) => Returned?.Invoke(entity);
        public void Spawn (IEntity entity) => Spawned?.Invoke(entity);
        public void Suiside (IEntity entity) => Suisided?.Invoke(entity);
        public void Hit () => Hited?.Invoke();
        public void Reflect (IEntity entity) => Reflected?.Invoke(entity);
        public void TopWallHit (IEntity entity) => TopWallHited?.Invoke(entity);
        public void Kill (IEntity self, IEntity target) => Killed?.Invoke(self, target);
        public void Destroy (IEntity entity) => Destroyed?.Invoke(entity);
    }
}