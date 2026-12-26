using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class EquipmentButtonTip : MonoBehaviour
{
    [SerializeField] private RectTransform _exclamationMark;
    [SerializeField] private Toggle _shopButton;
    private ISaveService _saveService;

    [Inject]
    public void Construct (ISaveService saveService) => _saveService = saveService;

    private void OnEnable ()
    {
        _exclamationMark.Disable();

        if (_saveService == null)
            return;

        if (_saveService.GameProgress.EquipmentOpened == false)
        {
            _exclamationMark.Enable();
            _shopButton.onValueChanged.AddListener(OnClick);
        }
    }

    private void OnDisable ()
    {
        _shopButton.onValueChanged.RemoveListener(OnClick);
    }

    private void OnClick (bool on)
    {
        _shopButton.onValueChanged.RemoveListener(OnClick);
        _exclamationMark.Disable();
        _saveService.GameProgress.EquipmentOpened = true;
        _saveService.Save();
    }
}
