using BigBalls.UI;
using UnityEngine;

namespace BigBalls.Services
{
    public interface IWindowService : IService
    {
        T Open<T>(GameObject payload = null)
            where T : WindowBase;

        WindowBase OpenPreviousWindow ();
        void CreateUIRoot();
        void CreateJoystick (IInputService inputService);
    }
}
