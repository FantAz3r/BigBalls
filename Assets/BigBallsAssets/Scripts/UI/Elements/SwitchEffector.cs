using UnityEngine;
using UnityEngine.UI;

public class SwitchEffector : MonoBehaviour
{
    [SerializeField] private Switch _switch;
    [SerializeField] private RectTransform _handle;
    [SerializeField] private Image _background;
    [SerializeField] private float _handleOffset = 30f;
    [SerializeField] private RectTransform _switchOn;
    [SerializeField] private RectTransform _switchOff;

    private Vector2 _handleStartPosition;
    private bool _isInitialized;

    private void Awake ()
    {
        _handleStartPosition = _handle.anchoredPosition;

        if (_switch != null)
            _switch.OnValueChanged += UpdateUI;
    }

    private void OnEnable ()
    {
        _isInitialized = true;
        UpdateUI(_switch != null && _switch.IsOn);
    }

    private void OnDestroy ()
    {
        if (_switch != null)
            _switch.OnValueChanged -= UpdateUI;
    }

    private void UpdateUI (bool isOn)
    {
        if (_isInitialized == false)
            return;

        if (_handle != null)
        {
            Vector2 targetPosition = _handleStartPosition;
            targetPosition.x = isOn ? _handleOffset : -_handleOffset;
            _handle.anchoredPosition = targetPosition;
        }

        if (_switchOn != null)
            _switchOn.gameObject.SetActive(isOn);

        if (_switchOff != null)
            _switchOff.gameObject.SetActive(isOn == false);
    }

    public void SetSwitchState (bool isOn)
    {
        if (_switch != null)
            _switch.IsOn = isOn;
    }
}