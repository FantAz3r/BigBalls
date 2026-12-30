using BigBalls.Configs;
using BigBalls.StaticData;
using UnityEngine;

namespace BigBalls.GameplayObjects
{
    public class Player : MonoBehaviour, IEntity
    {
        [field: SerializeField] public PlayerConfig PlayerConfig { get; private set; }
        [field: SerializeField] public ResourceCollector ResourceCollector { get; private set; }
        [field: SerializeField] public SquashOnShot SquashOnShot { get; private set; }
        [field: SerializeField] public TiltOnShot TiltOnShot { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public Transform WeaponSpawnPoint { get; private set; }
        [field: SerializeField] public Transform FirePoint { get; private set; }
        [field: SerializeField] public Cannon Cannon { get; private set; }
        [field: SerializeField] public WeaponViewer WeaponViewer { get; private set; }
        [field: SerializeField] public ArmorViewer ArmorViewer { get; private set; }
        [field: SerializeField] public EffectViewer EffectViewer { get; private set; }
        [field: SerializeField] public BounceTraectory BounceTraectory { get; private set; }

        public HealthHandler<Player> DeathHandler { get; private set; }
        public int Id { get; private set; }
        public PlayerAnimator PlayerAnimator { get; private set; }
        public Transform Transform => transform;
        public EntityEventHandler EventHandler { get; private set; }
        public StatHolder StatHolder { get; private set; }

        public Collider TriggerCollider => throw new System.NotImplementedException();

        private void Awake()
        {
            EventHandler = new EntityEventHandler();
        }

        private void OnDestroy()
        {
            EventHandler.Destroy(this);
            DeathHandler?.Unsubscribe();
        }

        public void Construct(int id, HealthHandler<Player> playerDeathHandler, StatHolder statHolder)
        {
            Id = id;
            DeathHandler = playerDeathHandler;
            StatHolder = statHolder;
        }
    }
}