using BigBalls.Services;
using UnityEngine;
using VContainer;

namespace BigBalls.UI
{
    public class WindowBase : MonoBehaviour, IWindow
    {
        private IInputService _inputService;

        [Inject]
        public void Construct(InputServiceAdapter inputServiceAdapter)
        {
            _inputService = inputServiceAdapter.Get();
        }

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

