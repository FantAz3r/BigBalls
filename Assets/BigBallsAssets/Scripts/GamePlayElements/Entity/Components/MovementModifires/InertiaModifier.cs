using UnityEngine;

public class InertiaModifier : MovementModifier
{
    private readonly float _slideDuration;
    private Vector3 _currentVelocity;
    private bool _initialized;

    public InertiaModifier(float slideDuration)
    {
        _slideDuration = Mathf.Max(0.01f, slideDuration);
        IsActive = true;
    }

    public override Vector3 Modify(Vector3 desiredVelocity)
    {
        if (!IsActive)
            return desiredVelocity;

        if (!_initialized)
        {
            _currentVelocity = desiredVelocity;
            _initialized = true;
            return _currentVelocity;
        }

        float desiredMag = desiredVelocity.magnitude;
        float currentMag = _currentVelocity.magnitude;

        if (desiredMag < 0.001f && currentMag < 0.001f)
        {
            _currentVelocity = Vector3.zero;
            return _currentVelocity;
        }

        float alpha = Mathf.Clamp01(Time.fixedDeltaTime / _slideDuration);
        _currentVelocity = Vector3.Lerp(_currentVelocity, desiredVelocity, alpha);

        if (_currentVelocity.sqrMagnitude < 0.0001f)
            _currentVelocity = Vector3.zero;

        return _currentVelocity;
    }
}
