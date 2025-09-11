using System;
using UnityEngine;

public class VerticalRotator
{
    private readonly Transform _transform;
    private readonly float _multiplier;
    private readonly float _minAngle;
    private readonly float _maxAngle;

    private float _angleX;

    public VerticalRotator(Transform transform, float multiplier, float minAngle, float maxAngle)
    {
        if (multiplier <= 0) 
            throw new ArgumentOutOfRangeException(nameof(multiplier));
        
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));
        _multiplier = multiplier;
        _minAngle = minAngle;
        _maxAngle = maxAngle;
        _angleX = _transform.localEulerAngles.x;
    }

    public void Rotate(float direction)
    {
        _angleX -= direction * _multiplier;
        _angleX = Mathf.Clamp(_angleX, _minAngle, _maxAngle);
        
        _transform.localEulerAngles = Vector3.right * _angleX;
    }
}
