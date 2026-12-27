using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class Switch : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private bool _isOn = false;

    [Header("Unity Events")]
    [SerializeField] private UnityEvent<bool> _onValueChangedUnity;
    [SerializeField] private UnityEvent _onTrue;
    [SerializeField] private UnityEvent _onFalse;

    public event Action<bool> OnValueChanged;

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn == value)
                return;

            _isOn = value;

            OnValueChanged?.Invoke(_isOn);
            _onValueChangedUnity?.Invoke(_isOn);

            if (_isOn)
                _onTrue?.Invoke();
            else
                _onFalse?.Invoke();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        IsOn = !IsOn;
    }

    public void SetWithoutNotify(bool value)
    {
        _isOn = value;
    }
}