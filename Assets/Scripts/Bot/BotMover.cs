using System;
using UnityEngine;

public class BotMover : IMovable
{
    private readonly BotSettings _settings;
    private readonly Rigidbody _rigidbody;
    private readonly Transform _transform;
    private readonly ISlopable _slopeHandler;
    private readonly StepHandler _stepHandler;

    public BotMover(BotSettings settings, Rigidbody rigidbody)
    {
        _settings = settings ? settings : throw new ArgumentNullException(nameof(settings));
        _rigidbody = rigidbody ? rigidbody : throw new ArgumentNullException(nameof(rigidbody));
        _transform = _rigidbody.transform;
        _slopeHandler = new BotSlopeHandler(_settings, _transform);
        _stepHandler = new StepHandler(_settings, _transform);
    }

    public void Move(Vector3 direction)
    {
        _transform.forward = direction;
        Vector3 directionAlongSurface = _slopeHandler.GetDirectionAlongSurface(_transform.forward);
        Vector3 movement = directionAlongSurface * (_settings.Speed * Time.fixedDeltaTime);

        if (_stepHandler.IsThereStepForward(directionAlongSurface))
        {
            movement.y += _settings.StepOffset;
        }

        _rigidbody.MovePosition(_transform.position + movement);
    }
}
