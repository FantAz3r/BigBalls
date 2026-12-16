using UnityEngine;
using UnityEngine.UI;

namespace BigBalls.UI
{
    public class SettingsView : PauseWindow
    {
        [field: SerializeField] public Button ExitButton { get; private set; }
    }
}
