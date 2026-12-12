using BigBalls.Infrastructure.DI;

namespace BigBalls.Infrastructure
{
    public class LoadingLevelState : IPayloadedState<LevelID>
    {
        private readonly ISceneLoader _sceneLoader;
        private readonly IGameStateMachine _gameStateMachine;

        private LevelID _currentLevel;
        private LevelID _previousLevel;

        public LoadingLevelState (ISceneLoader sceneLoader, IGameStateMachine gameStateMachine)
        {
            _sceneLoader = sceneLoader;
            _gameStateMachine = gameStateMachine;
        }

        public void Enter (LevelID level, bool autostart = false)
        {
            InitCurrentLevel(level, autostart);
        }

        public void Exit ()
        {
        }

        private void InitCurrentLevel (LevelID level, bool autostart = false)
        {
            _previousLevel = _currentLevel;
            _currentLevel = level;

            _sceneLoader.LoadSceneWithLoadingScreen(level.ToString(), () => InitGameLevel(autostart));
        }

        private void InitGameLevel (bool autostart = false)
        {
            _gameStateMachine.EnterIn<CreateLevelState, LevelID>(_currentLevel, autostart);
        }
    }
}