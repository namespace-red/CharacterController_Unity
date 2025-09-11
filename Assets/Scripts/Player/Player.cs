using System;
using UnityEngine;

[RequireComponent(typeof(PlayerSettings))]
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [SerializeField] private UserInput _userInput;
    
    private IMovable _mover;
    private HorizontalRotator _horizontalRotator;
    private VerticalRotator _verticalRotator;

    private void Awake()
    {
        if (_userInput == null)
            throw new NullReferenceException(nameof(_userInput));
        
        var characterController = GetComponent<CharacterController>();
        var playerSettings = GetComponent<PlayerSettings>();
        _mover = new PlayerMover(playerSettings, characterController);
        _horizontalRotator = new HorizontalRotator(transform, playerSettings.HorizontalSensitivity);
        _verticalRotator = new VerticalRotator(Camera.main.transform, playerSettings.VerticalSensitivity
            , playerSettings.MinVerticalAngle, playerSettings.MaxVerticalAngle);
    }

    private void FixedUpdate()
    {
        Vector3 direction = new Vector3(_userInput.HorizontalInput, 0, _userInput.VerticalInput);
        _mover.Move(direction);
    }

    private void LateUpdate()
    {
        _horizontalRotator.Rotate(_userInput.MouseXInput);
        _verticalRotator.Rotate(_userInput.MouseYInput);
    }
}
