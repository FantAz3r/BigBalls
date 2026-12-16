using Assets.BigBallsAssets.Scripts.Services;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Providers;
using BigBalls.Services;
using BigBalls.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BigBalls.Infrastructure.DI
{
    public class Bootstrap : LifetimeScope
    {
        //[SerializeField] private UpdateService _updateService;
        //[SerializeField] private ObjectContainer _objectContainer;
        //[SerializeField] private CoroutineRunner _coroutineRunner;
        //[SerializeField] private SceneContainerProvider _sceneContainer;

        //private IGameStateMachine _gameStateMachine;

        //protected override void Awake()
        //{
        //    DontDestroyOnLoad(this);
        //    base.Awake();
        //}

        //protected override void OnDestroy()
        //{
        //    _gameStateMachine = Container.Resolve<IGameStateMachine>();
        //    _gameStateMachine.EnterIn<GameSaveState>();
        //    base.OnDestroy();
        //}

        //protected override void Configure(IContainerBuilder builder)
        //{
        //    builder.Register<CreateLevelState>(Lifetime.Scoped);
        //    builder.RegisterEntryPoint<LevelEntryPoint>(Lifetime.Scoped);

        //    builder.RegisterComponent(_objectContainer);
        //    builder.Register<TileMover>(Lifetime.Scoped);
        //    builder.Register<LevelTimeline>(Lifetime.Scoped);

        //    RegisterModels(builder);
        //    RegisterServices(builder);
        //    RegisterFactories(builder);
        //    RegisterProviders(builder);

        //    //

        //    builder.RegisterEntryPoint<EntryPoint>(Lifetime.Singleton);
        //    builder.Register<IObjectResolverProvider, ObjectResolverProvider>(Lifetime.Singleton);
        //    builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);
        //    builder.Register<IGameStateMachine, GameStateMachine>(Lifetime.Singleton);

        //    BindStates(builder);
        //    BindServices(builder);
        //    BindProviders(builder);
        //    BindRepositories(builder);

        //    builder.Register<CardViewAnimator>(Lifetime.Singleton);
        //}

        //private void RegisterFactories(IContainerBuilder builder)
        //{
        //    builder.Register<TileFactory>(Lifetime.Scoped);
        //    builder.Register<LootSpawner>(Lifetime.Scoped);
        //    builder.Register<EnemySpawner>(Lifetime.Scoped);
        //    builder.Register<SoundSpawner>(Lifetime.Scoped);
        //    builder.Register<DamageTextFactory>(Lifetime.Scoped);
        //    builder.Register<IBallFactory, BallFactory>(Lifetime.Scoped);
        //    builder.Register<ILootFactory, LootFactory>(Lifetime.Scoped);
        //    builder.Register<IEnemyFactory, EnemyFactory>(Lifetime.Scoped);
        //    builder.Register<IPlayerFactory, PlayerFactory>(Lifetime.Scoped);
        //    builder.Register<IEffectFactory, EffectFactory>(Lifetime.Scoped);
        //    builder.Register<IParticleFactory, ParticleFactory>(Lifetime.Scoped);
        //}

        //private void RegisterServices(IContainerBuilder builder)
        //{
        //    builder.Register<IPoolService, PoolService>(Lifetime.Scoped);
        //    builder.Register<ISlotService, SlotService>(Lifetime.Scoped);
        //    builder.Register<IShopService, ShopService>(Lifetime.Scoped);
        //    builder.Register<IMergeService, MergeService>(Lifetime.Scoped);
        //    builder.Register<IBoosterService, BoosterService>(Lifetime.Scoped);
        //    builder.Register<IGameSpeedService, GameSpeedService>(Lifetime.Scoped);

        //    builder.Register<Resurecter>(Lifetime.Scoped);
        //    builder.Register<DebuffService>(Lifetime.Scoped);
        //    builder.Register<InputServiceAdapter>(Lifetime.Scoped);
        //    builder.RegisterEntryPoint<InputService>(Lifetime.Scoped).AsSelf();
        //    builder.RegisterEntryPoint<MobileInputService>(Lifetime.Scoped).AsSelf();

        //    builder.Register<DotTicker>(Lifetime.Scoped);
        //    builder.Register<ScoreCounter>(Lifetime.Scoped);
        //    builder.Register<CardSelector>(Lifetime.Scoped);
        //    builder.Register<DurationTimer>(Lifetime.Scoped);
        //    builder.Register<CurseRegistry>(Lifetime.Scoped);
        //    builder.Register<DebuffRegistry>(Lifetime.Scoped);
        //    builder.Register<IWinService, WinService>(Lifetime.Scoped);
        //    builder.Register<IDropService, DropService>(Lifetime.Scoped);
        //    builder.Register<ILouseService, LouseService>(Lifetime.Scoped);
        //    builder.Register<IDamageService, DamageService>(Lifetime.Scoped);
        //    builder.Register<ISpatialService, SpatialService>(Lifetime.Scoped);
        //    builder.Register<IRaycastService, RaycastService>(Lifetime.Transient);
        //}

        //private void RegisterProviders(IContainerBuilder builder)
        //{
        //    builder.Register<ICameraProvider, CameraProvider>(Lifetime.Scoped);
        //    builder.Register<IPlayerProvider, PlayerProvider>(Lifetime.Scoped);
        //    builder.Register<IEntityRepository, EntityRepository>(Lifetime.Scoped);

        //    builder.RegisterComponent(_sceneContainer)
        //        .As<ISceneContainerProvider>();
        //}

        //private void RegisterModels(IContainerBuilder builder)
        //{
        //    builder.Register<IWalletModel, WalletModel>(Lifetime.Scoped);
        //    builder.Register<IWalletModel, WalletModel>(Lifetime.Scoped);
        //    builder.Register<IPlayerExperience, PlayerExperienceModel>(Lifetime.Scoped);

        //    builder.Register<LootMediator>(Lifetime.Scoped).AsImplementedInterfaces();
        //}

        //private void BindStates(IContainerBuilder builder)
        //{
        //    builder.Register<LoadingLevelState>(Lifetime.Singleton);
        //    builder.Register<GameSaveState>(Lifetime.Singleton);
        //}

        //private void BindServices(IContainerBuilder builder)
        //{
        //    builder.Register<ITimeService, TimeService>(Lifetime.Singleton);
        //    builder.Register<ILevelLoadingService, LevelLoadingService>(Lifetime.Singleton);
        //    builder.Register<IResourceLoader, ResourceLoader>(Lifetime.Singleton);
        //    builder.Register<IUIFactory, UIFactory>(Lifetime.Singleton);
        //    builder.Register<IWindowService, WindowService>(Lifetime.Singleton);
        //    builder.Register<IIdentifierService, IdentifierService>(Lifetime.Scoped);
        //    builder.Register<IBallUnlockService, BallUnlockService>(Lifetime.Singleton);
        //    builder.Register<ISoundService, SoundService>(Lifetime.Scoped);

        //    builder.Register<ITranslateService, YGTranslateService>(Lifetime.Singleton);
        //    builder.Register<ISaveService, YGSaveService>(Lifetime.Singleton);
        //    builder.Register<IDeviceService, YGDeviceService>(Lifetime.Singleton);
        //    builder.Register<IADVServise, YGADVService>(Lifetime.Singleton);
        //    builder.Register<ILiderboardService, YGLiderboardService>(Lifetime.Singleton);

        //    builder.RegisterComponent(_updateService).As<IUpdateService>();
        //    builder.RegisterComponent(_coroutineRunner).As<ICoroutineRunner>();

        //    builder.Register<BallTreeModel>(Lifetime.Singleton);
        //    builder.Register<GlobalWallet>(Lifetime.Singleton);
        //    builder.Register<PlayerAttackService>(Lifetime.Singleton);
        //    builder.Register<ChestCalculator>(Lifetime.Singleton);
        //    builder.Register<DamageCalculator>(Lifetime.Singleton);

        //    builder.Register<SoundSettingsController>(Lifetime.Singleton);
        //    builder.Register<SoundSettingsSaver>(Lifetime.Singleton);
        //    builder.Register<VolumeService>(Lifetime.Singleton);
        //    builder.Register<LanguageSettingsController>(Lifetime.Singleton);
        //    builder.Register<LevelTimeCounter>(Lifetime.Singleton);
        //}

        //private void BindProviders(IContainerBuilder builder)
        //{
        //    builder.Register<IItemConainerProvider, ItemConatinerProvider>(Lifetime.Singleton);
        //}

        //private void BindRepositories(IContainerBuilder builder)
        //{
        //    builder.Register<BallRepository>(Lifetime.Singleton);
        //    builder.Register<ArtefactsRepository>(Lifetime.Singleton);
        //    builder.Register<WeaponRepository>(Lifetime.Singleton);
        //    builder.Register<ArmorRepository>(Lifetime.Singleton);
        //    builder.Register<HelmetRepository>(Lifetime.Singleton);
        //}
    }
}
