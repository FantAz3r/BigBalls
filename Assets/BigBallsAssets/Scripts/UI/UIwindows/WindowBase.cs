using Assets.BigBallsAssets.Scripts.Data.Enums;
using UnityEngine;

namespace BigBalls.UI
{
    public class WindowBase : MonoBehaviour
    {
        [field: SerializeField]
        public WindowContainer Container { get; private set; } = WindowContainer.Safe;

        public virtual void Open()
        {
            gameObject.SetActive(true);
        }

        public virtual void Close(bool foreClose = false)
        {
            gameObject.SetActive(false);
        }
    }
}

