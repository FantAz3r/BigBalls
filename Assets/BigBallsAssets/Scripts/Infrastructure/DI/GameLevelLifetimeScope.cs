using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Providers;
using BigBalls.Services;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BigBalls.Infrastructure.DI
{
    public class GameLevelLifetimeScope : LifetimeScope
    {
        [SerializeField] private SceneContainerProvider _sceneContainer;
        [SerializeField] private ObjectContainer _objectContainer;

        protected override void Configure (IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<LevelEntryPoint>(Lifetime.Scoped);
            builder.Register<CreateLevelState>(Lifetime.Scoped);

            builder.RegisterComponent(_objectContainer);
            builder.Register<LevelTimeline>(Lifetime.Scoped);
            builder.Register<TileMover>(Lifetime.Scoped);

            RegisterServices(builder);
            RegisterFactories(builder);
            RegisterProviders(builder);
            RegisterModels(builder);
        }

        private void RegisterFactories (IContainerBuilder builder)
        {
            builder.Register<IParticleFactory, ParticleFactory>(Lifetime.Scoped);
            builder.Register<IPlayerFactory, PlayerFactory>(Lifetime.Scoped);
            builder.Register<IEffectFactory, EffectFactory>(Lifetime.Scoped);
            builder.Register<IEnemyFactory, EnemyFactory>(Lifetime.Scoped);
            builder.Register<IBallFactory, BallFactory>(Lifetime.Scoped);
            builder.Register<ILootFactory, LootFactory>(Lifetime.Scoped);
            builder.Register<TileFactory>(Lifetime.Scoped);
            builder.Register<EnemySpawner>(Lifetime.Scoped);
            builder.Register<LootSpawner>(Lifetime.Scoped);
            builder.Register<DamageTextFactory>(Lifetime.Scoped);
            builder.Register<SoundSpawner>(Lifetime.Scoped);
        }

        private void RegisterServices (IContainerBuilder builder)
        {
            builder.Register<IMergeService, MergeService>(Lifetime.Scoped);
            builder.Register<IPoolService, PoolService>(Lifetime.Scoped);
            builder.Register<ISlotService, SlotService>(Lifetime.Scoped);
            builder.Register<IBoosterService, BoosterService>(Lifetime.Scoped);
            builder.Register<IShopService, ShopService>(Lifetime.Scoped);
            builder.Register<IGameSpeedService, GameSpeedService>(Lifetime.Scoped);

            builder.Register<DebuffService>(Lifetime.Scoped);
            builder.RegisterEntryPoint<InputService>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<MobileInputService>(Lifetime.Scoped).AsSelf();
            builder.Register<InputServiceAdapter>(Lifetime.Scoped);
            builder.Register<Resurecter>(Lifetime.Scoped);

            builder.Register<IDamageService, DamageService>(Lifetime.Scoped);
            builder.Register<IRaycastService, RaycastService>(Lifetime.Transient);
            builder.Register<ILouseService, LouseService>(Lifetime.Scoped);
            builder.Register<IWinService, WinService>(Lifetime.Scoped);
            builder.Register<IDropService, DropService>(Lifetime.Scoped);
            builder.Register<ISpatialService, SpatialService>(Lifetime.Scoped);
            builder.Register<CardSelector>(Lifetime.Scoped);
            builder.Register<DotTicker>(Lifetime.Scoped);
            builder.Register<DurationTimer>(Lifetime.Scoped);
            builder.Register<DebuffRegistry>(Lifetime.Scoped);
            builder.Register<CurseRegistry>(Lifetime.Scoped);
            builder.Register<ScoreCounter>(Lifetime.Scoped);
        }

        private void RegisterProviders (IContainerBuilder builder)
        {
            builder.Register<IEntityRepository, EntityRepository>(Lifetime.Scoped);
            builder.Register<ICameraProvider, CameraProvider>(Lifetime.Scoped);
            builder.Register<IPlayerProvider, PlayerProvider>(Lifetime.Scoped);
            builder.RegisterComponent(_sceneContainer)
                .As<ISceneContainerProvider>();
        }

        private void RegisterModels (IContainerBuilder builder)
        {
            builder.Register<IWalletModel, WalletModel>(Lifetime.Scoped);
            builder.Register<LootMediator>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.Register<IPlayerExperience, PlayerExperienceModel>(Lifetime.Scoped);
            builder.Register<IWalletModel, WalletModel>(Lifetime.Scoped);
        }

        protected override void OnDestroy ()
        {
            Container.Resolve<CreateLevelState>().Exit();
            base.OnDestroy();
        }
    }
}

