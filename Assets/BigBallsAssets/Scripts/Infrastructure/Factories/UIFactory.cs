using System;
using System.Collections.Generic;
using Assets.BigBallsAssets.Scripts.Data.Enums;
using BigBalls.Configs;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace BigBalls.Factories
{
    [Preserve]
    public class UIFactory : IUIFactory
    {
        private readonly WindowData _windowData;
        private readonly IResourceLoader _resourceLoader;
        private readonly IObjectResolverProvider _resolverProvider;
        private readonly Dictionary<Type, WindowBase> _windowCache = new();

        public UIFactory(IResourceLoader resourceLoader, IObjectResolverProvider resolverProvider)
        {
            _resourceLoader = resourceLoader;
            _resolverProvider = resolverProvider;
            _windowData = _resourceLoader.Load<WindowData>();
        }

        public UIRoot UIRoot { get; private set; }

        public T Get<T>()
            where T : WindowBase
        {
            Type type = typeof(T);

            if (_windowCache.ContainsKey(type))
            {
                return (T)_windowCache[type];
            }

            T window = CreateWindow<T>();
            window.Close(true);

            _windowCache.Add(type, window);

            return window;
        }

        public void CreateUIRoot()
        {
            UIRoot = _resolverProvider.CurrentResolver.Instantiate(_resourceLoader.Load<UIRoot>());
        }

        public void CreateJoystick(IInputService inputService)
        {
            if (inputService.GetSelf() is MobileInputService mobileInput)
            {
                mobileInput.Init(UIRoot.MoveJoystick, UIRoot.RotateJoystick, UIRoot.AttackButton);
            }
        }

        public void ClearCache()
        {
            _windowCache.Clear();
        }

        private T CreateWindow<T>()
            where T : WindowBase
        {
            T prefab = _windowData.Get<T>();
            Transform parent = GetParent(prefab.Container);

            T window = _resolverProvider.CurrentResolver.Instantiate(prefab, parent);
            _resolverProvider.CurrentResolver.Inject(window);

            return window;
        }

        private Transform GetParent(WindowContainer container)
        {
            if (UIRoot == null)
            {
                CreateUIRoot();
            }

            return container switch
            {
                WindowContainer.None => throw new ArgumentException(),
                WindowContainer.Safe => UIRoot.SafeAreaUIHolder,
                WindowContainer.Background => UIRoot.BackgroundUIHolder,
                _ => throw new NotImplementedException(),
            };
        }
    }
}
