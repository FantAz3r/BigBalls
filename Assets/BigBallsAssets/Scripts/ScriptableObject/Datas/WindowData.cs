using System;
using System.Linq;
using BigBalls.UI;
using UnityEngine;

namespace BigBalls.Configs
{
    [CreateAssetMenu(fileName = "Data", menuName = "Datas/WindowData")]
    public class WindowData : ScriptableObject
    {
        [SerializeField] private WindowBase[] _windows;

        private void OnValidate()
        {
            _windows = _windows.Distinct().ToArray();
        }

        public T Get<T>()
            where T : WindowBase
        {
            Type type = typeof(T);

            return (T)_windows.First(window => window.GetType() == type);
        }
    }
}
