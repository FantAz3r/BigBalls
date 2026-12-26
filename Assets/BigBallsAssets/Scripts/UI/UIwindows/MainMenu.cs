using UnityEngine;
using UnityEngine.UI;

namespace BigBalls.UI
{
    public class MainMenu : WindowBase
    {
        [field: SerializeField] public Button PlayButton { get; private set; }
        [field: SerializeField] public Button SettingsButton { get; private set; }
        [field: SerializeField] public Button LeaderboardButton { get; private set; }

        [field: SerializeField] public Button ShopButton { get; private set; }
        [field: SerializeField] public Button BallTreeButton { get; private set; }
        [field: SerializeField] public Button SelectLevelButton { get; private set; }
        [field: SerializeField] public Button InventoryButton { get; private set; }
    }
}
