using BigBalls.UI;

namespace BigBalls.Services
{
    public interface IUIFactory : IService
    {
        UIRoot UIRoot { get; }

        void ClearCache();
        void CreateUIRoot();
        void CreateJoystick(IInputService inputService);

        T Get<T>()
            where T : WindowBase;
    }
}
