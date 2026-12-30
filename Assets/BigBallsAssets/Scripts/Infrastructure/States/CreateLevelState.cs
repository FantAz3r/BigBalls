using Assets.BigBallsAssets.Scripts.Extensions;
using BigBalls.Configs;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Providers;
using BigBalls.Services;
using BigBalls.UI;
using Unity.VisualScripting;
using UnityEngine;
using VContainer.Unity;

namespace BigBalls.Infrastructure
{
    public class CreateLevelState : IPayloadedState<LevelID>
    {
        private readonly IObjectResolverProvider _objectResolverProvider;
        private readonly IPlayerFactory _playerFactory;
        private readonly IWindowService _windowService;
        private readonly IUpdateService _updateService;
        private readonly IUIFactory _uIFactory;
        private readonly ITimeService _timeService;
        private readonly IResourceLoader _resourceLoader;
        private readonly IPoolService _poolService;
        private readonly SoundSettingsController _soundSettingsController;
        private readonly TileFactory _tileGenerator;
        private readonly TileMover _tileMover;
        private readonly LevelTimeline _levelTimeline;
        private readonly BallRepository _ballsRepository;
        private readonly ArtefactsRepository _artefactsRepository;
        private readonly WeaponRepository _weaponRepository;
        private readonly ArmorRepository _armorRepository;
        private readonly HelmetRepository _helmetRepository;
        private readonly IWinService _winService;
        private readonly ILouseService _louseService;
        private readonly ICameraProvider _cameraProvider;
        private readonly ISaveService _saveService;
        private readonly IInputService _inputService;
        private readonly ISceneContainerProvider _sceneContainerProvider;
        private readonly IWalletModel _walletModel;
        private readonly ISoundService _soundService;
        private readonly SoundSpawner _soundSpawner;
        private readonly ILootFactory _lootFactory;
        private readonly IDeviceService _deviceService;
        private readonly LevelTimeCounter _levelTimeCounter;
        private readonly ScoreCounter _scoreCounter;
        private readonly GlobalWallet _globalWallet;
        private readonly LanguageSettingsController _languageSettings;

        private MainMenu _mainMenu;
        private BackgroundAudioPlayer _backgroundSounds;
        public CreateLevelState(
            IObjectResolverProvider objectResolverProvider,
            IPlayerFactory playerFactory,
            IWindowService windowService,
            IUpdateService updateService,
            IUIFactory uIFactory,
            ITimeService timeService,
            IResourceLoader resourceLoader,
            IPoolService poolService,
            SoundSettingsController soundSettingsController,
            TileFactory tileGenerator,
            TileMover tileMover,
            LevelTimeline levelTimeline,
            BallRepository ballsRepository,
            ArtefactsRepository artefactsRepository,
            WeaponRepository weaponRepository,
            ArmorRepository armorRepository,
            HelmetRepository helmetRepository,
            IWinService winService,
            ILouseService louseService,
            ICameraProvider cameraProvider,
            ISaveService saveService,
            InputServiceAdapter inputServiceAdapter,
            ISceneContainerProvider sceneContainerProvider,
            IWalletModel walletModel,
            ISoundService soundService,
            SoundSpawner soundSpawner,
            ILootFactory lootFactory,
            IDeviceService deviceService,
            LevelTimeCounter levelTimeCounter,
            ScoreCounter scoreCounter,
            GlobalWallet globalWallet,
            LanguageSettingsController languageSettings)
        {
            _objectResolverProvider = objectResolverProvider;
            _playerFactory = playerFactory;
            _windowService = windowService;
            _updateService = updateService;
            _uIFactory = uIFactory;
            _timeService = timeService;
            _resourceLoader = resourceLoader;
            _poolService = poolService;
            _soundSettingsController = soundSettingsController;
            _tileGenerator = tileGenerator;
            _tileMover = tileMover;
            _levelTimeline = levelTimeline;
            _ballsRepository = ballsRepository;
            _artefactsRepository = artefactsRepository;
            _weaponRepository = weaponRepository;
            _armorRepository = armorRepository;
            _helmetRepository = helmetRepository;
            _winService = winService;
            _louseService = louseService;
            _cameraProvider = cameraProvider;
            _saveService = saveService;
            _inputService = inputServiceAdapter.Get();
            _sceneContainerProvider = sceneContainerProvider;
            _walletModel = walletModel;
            _soundService = soundService;
            _soundSpawner = soundSpawner;
            _lootFactory = lootFactory;
            _deviceService = deviceService;
            _levelTimeCounter = levelTimeCounter;
            _scoreCounter = scoreCounter;
            _globalWallet = globalWallet;
            _languageSettings = languageSettings;
        }

        public LevelConfig LevelConfig { get; private set; }
        public bool IsGameStarted { get; private set; }
        public LevelID CurrentLevel { get; private set; }

        public void Enter(LevelID level, bool autoStart = false)
        {
            _globalWallet.View();
            _soundSettingsController.ApplyAll();
            CurrentLevel = level;
            _saveService.GameProgress.Level = (int)level;
            _windowService.CreateUIRoot();

            if (autoStart == false)
            {
                _mainMenu = _windowService.Open<MainMenu>();
                _mainMenu.ShopButton.Subscribe(OpenWindow<Shop>);
                _mainMenu.PlayButton.Subscribe(OnPlayButtonClick);
                _mainMenu.BallTreeButton.Subscribe(OpenWindow<BallTreeUI>);
                _mainMenu.SettingsButton.Subscribe(OpenWindow<SettingsView>);
                _mainMenu.InventoryButton.Subscribe(OpenWindow<CardInventory>);
                _mainMenu.LeaderboardButton.Subscribe(OpenWindow<LeaderBoard>);
                _mainMenu.SelectLevelButton.Subscribe(OpenWindow<LevelSelectionPanel>);

                _uIFactory.UIRoot.GlobalWalletView.Enable();
            }

            LevelConfig = _resourceLoader.Load<LevelData>().Get(level);
            _tileGenerator.StartSpawn(LevelConfig);

            _poolService.SetCurrentLevelConfig(LevelConfig);
            _poolService.InitializePools();

            _uIFactory.Get<CardInventory>();

            Camera camera = CreateCamera();
            CameraOrbit cameraOrbit = camera.GetComponent<CameraOrbit>();
            Player player = _playerFactory.Create();
            cameraOrbit.StartOrbit(player.transform);

            _inputService.Start();
            _inputService.EnableCamera();
            _soundSpawner.Enable();
            _languageSettings.ApplySavedLanguage();

            BackgroundAudioPlayer audioPlayerPrefab = _resourceLoader.Load<BackgroundAudioPlayer>();
            _backgroundSounds = _objectResolverProvider.CurrentResolver.Instantiate(audioPlayerPrefab);
            _backgroundSounds.PlayMenu();

            if (autoStart)
            {
                OnPlayButtonClick();
            }
        }

        private void OpenWindow<T>()
            where T : WindowBase
        {
            _mainMenu.Close();
            _windowService.Open<T>();
        }

        private void OnPlayButtonClick()
        {
            _backgroundSounds.StopSound();
            CameraOrbit cameraOrbit = _cameraProvider.Camera.GetComponent<CameraOrbit>();
            cameraOrbit.StopOrbit();
            CameraSmoothTransition cameraTransition = _cameraProvider.Camera.GetComponent<CameraSmoothTransition>();
            cameraTransition.MoveCamera(OnCameraReplaced);

            _sceneContainerProvider.BackgroundLooper.StartMove();
            _soundSpawner.Spawn(SoundType.StartGame);
            _uIFactory.Get<MainMenu>().Close();
            _uIFactory.UIRoot.GlobalWalletView.Disable();
            _levelTimeline.Start(LevelConfig);
            _winService.SetLevelConfig(LevelConfig);
            _louseService.SetLevelConfig(LevelConfig);
            _levelTimeCounter.Start();
            _scoreCounter.Start(CurrentLevel);
            CreateGameUI();
            IsGameStarted = true;
        }

        private void OnCameraReplaced()
        {
            RoadColliderPlacer colliderPlacer = _cameraProvider.Camera.GetComponent<RoadColliderPlacer>();
            colliderPlacer.PlaceWalls();

            if (_deviceService.IsDecktop == false)
            {
                _windowService.CreateJoystick(_inputService);
            }

            _tileMover.Start();

            _inputService.EnableUI();
            _inputService.EnablePlayer();
            _inputService.DisableCamera();
            _inputService.EnableGameplayInput();
            _playerFactory.OnPlayerSpawned();
            _backgroundSounds.PlayGame();
            _uIFactory.Get<HUD>().GameTutorial.Open();
        }

        private Camera CreateCamera()
        {
            Camera prefab = _resourceLoader.Load<Camera>();
            Camera camera = _objectResolverProvider.CurrentResolver.Instantiate(prefab);
            _cameraProvider.Camera = camera;

            return camera;
        }

        private void CreateGameUI()
        {
            _windowService.Open<HUD>();
            _uIFactory.Get<HUD>().WaveViewer.StartView(LevelConfig);
            _uIFactory.UIRoot.GlobalWalletView.Disable();
        }

        public void Exit()
        {
            if (_mainMenu != null)
            {
                _mainMenu.ShopButton.Subscribe(OpenWindow<Shop>);
                _mainMenu.PlayButton.Unsubscribe(OnPlayButtonClick);
                _mainMenu.BallTreeButton.Unsubscribe(OpenWindow<BallTreeUI>);
                _mainMenu.InventoryButton.Subscribe(OpenWindow<CardInventory>);
                _mainMenu.SettingsButton.Unsubscribe(OpenWindow<SettingsView>);
                _mainMenu.LeaderboardButton.Unsubscribe(OpenWindow<LeaderBoard>);
                _mainMenu.SelectLevelButton.Subscribe(OpenWindow<LevelSelectionPanel>);
            }

            IsGameStarted = false;

            _walletModel.PutAccumulatedCoins();

            _ballsRepository.Save();
            _artefactsRepository.Save();
            _weaponRepository.Save();
            _armorRepository.Save();
            _helmetRepository.Save();

            _saveService.Save();

            _inputService.Dispose();

            _scoreCounter.Stop();
            _levelTimeCounter.Stop();
            _levelTimeCounter.Reset();
            _lootFactory.Disable();
            _tileMover.Stop();
            _levelTimeline.Stop();
            _updateService.Clear();
            _soundService.StopAll();
            _soundSpawner.Disable();
            _poolService.ClearAllPools();
            _uIFactory.ClearCache();
            _timeService.SetTimescale(1);
        }
    }
}
