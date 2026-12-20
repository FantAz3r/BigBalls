using System;

public class PlayerAttackService
{
    private bool _isAutoAttack;
    public event Action<bool> AutoAttackChanged;

    public bool IsAutoAttack
    {
        get => _isAutoAttack;
        set
        {
            if (_isAutoAttack == value)
                return;

            _isAutoAttack = value;
            AutoAttackChanged?.Invoke(value);
        }
    }

    public void AutoAttack(bool isOn)
    {
        IsAutoAttack = isOn;
    }
}