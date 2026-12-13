using Assets.BigBallsAssets.Scripts.Services;
using BigBalls.Factories;
using BigBalls.Providers;
using BigBalls.Services;
using BigBalls.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BigBalls.Infrastructure.DI
{
    public class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private CoroutineRunner _coroutineRunner;
        [SerializeField] private UpdateService _updateService;
        private IGameStateMachine _gameStateMashine;

        protected override void Configure (IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<EntryPoint>(Lifetime.Singleton);
            builder.Register<IObjectResolverProvider, ObjectResolverProvider>(Lifetime.Singleton);
            builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);
            builder.Register<IGameStateMachine, GameStateMachine>(Lifetime.Singleton);

            BindStates(builder);
            BindServices(builder);
            BindProviders(builder);
            BindRepositories(builder);

            builder.Register<CardViewAnimator>(Lifetime.Singleton);
        }

        private void BindStates (IContainerBuilder builder)
        {
            builder.Register<LoadingLevelState>(Lifetime.Singleton);
            builder.Register<GameSaveState>(Lifetime.Singleton);
        }

        private void BindServices (IContainerBuilder builder)
        {
            builder.Register<ITimeService, TimeService>(Lifetime.Singleton);
            builder.Register<ILevelLoadingService, LevelLoadingService>(Lifetime.Singleton);
            builder.Register<IResourceLoader, ResourceLoader>(Lifetime.Singleton);
            builder.Register<IUIFactory, UIFactory>(Lifetime.Singleton);
            builder.Register<IWindowService, WindowService>(Lifetime.Singleton);
            builder.Register<IIdentifierService, IdentifierService>(Lifetime.Scoped);
            builder.Register<IBallUnlockService, BallUnlockService>(Lifetime.Singleton);
            builder.Register<ISoundService, SoundService>(Lifetime.Scoped);

            builder.Register<ITranslateService, YGTranslateService>(Lifetime.Singleton);
            builder.Register<ISaveService, YGSaveService>(Lifetime.Singleton);
            builder.Register<IDeviceService, YGDeviceService>(Lifetime.Singleton);
            builder.Register<IADVServise, YGADVService>(Lifetime.Singleton);
            builder.Register<ILiderboardService, YGLiderboardService>(Lifetime.Singleton);

            builder.RegisterComponent(_updateService).As<IUpdateService>();
            builder.RegisterComponent(_coroutineRunner).As<ICoroutineRunner>();

            builder.Register<BallTreeModel>(Lifetime.Singleton);
            builder.Register<GlobalWallet>(Lifetime.Singleton);
            builder.Register<PlayerAttackService>(Lifetime.Singleton);
            builder.Register<ChestCalculator>(Lifetime.Singleton);
            builder.Register<DamageCalculator>(Lifetime.Singleton);


            builder.Register<SoundSettingsController>(Lifetime.Singleton);
            builder.Register<SoundSettingsSaver>(Lifetime.Singleton);
            builder.Register<VolumeService>(Lifetime.Singleton);
            builder.Register<LanguageSettingsController>(Lifetime.Singleton);
            builder.Register<LevelTimeCounter>(Lifetime.Singleton);
        }

        private void BindProviders (IContainerBuilder builder)
        {
            builder.Register<IItemConainerProvider, ItemConatinerProvider>(Lifetime.Singleton);
        }

        private void BindRepositories (IContainerBuilder builder)
        {
            builder.Register<BallRepository>(Lifetime.Singleton);
            builder.Register<ArtefactsRepository>(Lifetime.Singleton);
            builder.Register<WeaponRepository>(Lifetime.Singleton);
            builder.Register<ArmorRepository>(Lifetime.Singleton);
            builder.Register<HelmetRepository>(Lifetime.Singleton);
        }

        protected override void OnDestroy ()
        {
            _gameStateMashine = Container.Resolve<IGameStateMachine>();
            _gameStateMashine.EnterIn<GameSaveState>();
            base.OnDestroy();
        }
    }
}
