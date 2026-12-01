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

        float distance = Vector3.Distance(_currentVelocity, desiredVelocity);
        float maxDelta = distance / Mathf.Max(_slideDuration, 0.0001f) * Time.fixedDeltaTime;

        _currentVelocity = Vector3.MoveTowards(_currentVelocity, desiredVelocity, maxDelta);

        if (_currentVelocity.sqrMagnitude < 0.0001f)
            _currentVelocity = Vector3.zero;
        return _currentVelocity;
    }
}
