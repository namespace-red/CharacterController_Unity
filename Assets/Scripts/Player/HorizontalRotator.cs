using System;
using UnityEngine;

public class HorizontalRotator
{
    private readonly Transform _transform;
    private readonly float _multiplier;

    public HorizontalRotator(Transform transform, float multiplier)
    {
        if (multiplier <= 0) 
            throw new ArgumentOutOfRangeException(nameof(multiplier));
        
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));
        _multiplier = multiplier;
    }

    public void Rotate(float direction)
    {
        _transform.Rotate(_transform.up * (direction * _multiplier));
    }
}
