using System;
using System.Collections.Generic;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.Scripting;

namespace BigBalls.Services
{
    [Preserve]
    public class WindowService : IWindowService
    {
        private readonly IUIFactory _uiFactory;
        private readonly Dictionary<Type, Func<WindowBase>> _actionMap;
        private WindowBase _currentWindow = null;
        private WindowBase _previousWindow = null;

        public WindowService(IUIFactory uiFactory)
        {
            _uiFactory = uiFactory;

            _actionMap = new Dictionary<Type, Func<WindowBase>>()
            {
                [typeof(HUD)] = _uiFactory.Get<HUD>,
                [typeof(Shop)] = _uiFactory.Get<Shop>,
                [typeof(MainMenu)] = _uiFactory.Get<MainMenu>,
                [typeof(BallTreeUI)] = _uiFactory.Get<BallTreeUI>,
                [typeof(Background)] = _uiFactory.Get<Background>,
                [typeof(LeaderBoard)] = _uiFactory.Get<LeaderBoard>,
                [typeof(PauseWindow)] = _uiFactory.Get<PauseWindow>,
                [typeof(WinLevelMenu)] = _uiFactory.Get<WinLevelMenu>,
                [typeof(SettingsView)] = _uiFactory.Get<SettingsView>,
                [typeof(CardInventory)] = _uiFactory.Get<CardInventory>,
                [typeof(SplitingPanel)] = _uiFactory.Get<SplitingPanel>,
                [typeof(LouseLevelMenu)] = _uiFactory.Get<LouseLevelMenu>,
                [typeof(CardSelectionMenu)] = _uiFactory.Get<CardSelectionMenu>,
                [typeof(ChestItemDropView)] = _uiFactory.Get<ChestItemDropView>,
                [typeof(LevelSelectionPanel)] = _uiFactory.Get<LevelSelectionPanel>,
            };
        }

        public WindowBase Open<T>(GameObject payload = null)
            where T : WindowBase
        {
            return Get(typeof(T));
        }

        public WindowBase OpenPreviousWindow()
        {
            return Get(_previousWindow.GetType());
        }

        private WindowBase Get(Type type)
        {
            if (_currentWindow != null && type == _currentWindow.GetType())
            {
                return null;
            }

            if (_currentWindow != null)
            {
                _currentWindow.Close();
            }

            _previousWindow = _currentWindow;
            _currentWindow = _actionMap[type].Invoke();

            if (_currentWindow != null)
            {
                _currentWindow.Open();
            }

            return _currentWindow;
        }

        public void CreateUIRoot()
        {
            _uiFactory.CreateUIRoot();
        }

        public void CreateJoystick(IInputService inputService)
        {
            _uiFactory.CreateJoystick(inputService);
        }
    }
}
