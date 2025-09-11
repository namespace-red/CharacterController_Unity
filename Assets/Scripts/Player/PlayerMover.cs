using System;
using UnityEngine;

public class PlayerMover : IMovable
{
    private readonly PlayerSettings _settings;
    private readonly CharacterController _characterController;
    private readonly Transform _transform;
    private readonly ISlopable _slopeHandler;

    public PlayerMover(PlayerSettings playerSettings, CharacterController characterController)
    {
        _characterController = characterController ? characterController : throw new ArgumentNullException(nameof(characterController));
        _settings = playerSettings ? playerSettings : throw new ArgumentNullException(nameof(playerSettings));
        _transform = _characterController.transform;
        _slopeHandler = new CharacterSlopeHandler(_settings, _transform);
    }

    public void Move(Vector3 direction)
    {
        Vector3 movement;

        if (_characterController.isGrounded)
        {
            movement = Vector3.down * _settings.Downforce;
            
            if (direction.x != 0)
            {
                Vector3 rightAlongSurface = _slopeHandler.GetDirectionAlongSurface(_transform.right);
                movement += rightAlongSurface * (_settings.StrafeSpeed * direction.x);
            }

            if (direction.z != 0)
            {
                Vector3 forwardAlongSurface = _slopeHandler.GetDirectionAlongSurface(_transform.forward);
                movement += forwardAlongSurface * (_settings.Speed * direction.z);
            }
            
        }
        else
        {
            movement = _characterController.velocity + Physics.gravity * _settings.GravityFactor;
        }

        movement *= Time.fixedDeltaTime;
        _characterController.Move(movement);
    }
}
