using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class LevelSelectButtonTip : MonoBehaviour
{
    [SerializeField] private RectTransform _exclamationMark;
    [SerializeField] private Button _shopButton;
    private ISaveService _saveService;

    [Inject]
    public void Construct (ISaveService saveService) => _saveService = saveService;

    private void OnEnable ()
    {
        _exclamationMark.Disable();

        if (_saveService == null)
            return;

        if (_saveService.GameProgress.LevelSelectOpened == false)
        {
            _exclamationMark.Enable();
            _shopButton.onClick.AddListener(OnClick);
        }
    }

    private void OnDisable ()
    {
        _shopButton.onClick.RemoveListener(OnClick);
    }

    private void OnClick ()
    {
        _shopButton.onClick.RemoveListener(OnClick);
        _saveService.GameProgress.LevelSelectOpened = true;
        _saveService.Save();
    }
}
