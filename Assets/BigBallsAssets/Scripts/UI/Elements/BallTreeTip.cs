using UnityEngine;
using VContainer;

public class BallTreeTip : MonoBehaviour
{
    [SerializeField] private RectTransform _exclamationMark;

    private BallRepository _ballRepository;

    [Inject]
    public void Construct(BallRepository ballRepository)
    {
        _ballRepository = ballRepository;
    }

    private void OnEnable()
    {
        _exclamationMark.Disable();

        if (_ballRepository == null)
            return;

        foreach(var model in _ballRepository.AllModels.Values)
        {
            if(model.ItemEXP >= model.EXPForNextLevel && model.IsOpen)
            {
                _exclamationMark.Enable();
                return;
            }
        }
    }
}
