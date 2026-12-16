using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.BigBallsAssets.Scripts.Extensions
{
    public static class ButtonExtension
    {
        public static void Subscribe(this Button button, UnityAction action)
        {
            button.onClick.AddListener(action);
        }

        public static void Unsubscribe(this Button button, UnityAction action)
        {
            button.onClick.AddListener(action);
        }
    }
}
