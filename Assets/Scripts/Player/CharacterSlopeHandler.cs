using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSlopeHandler : ISlopable
{
    private readonly PlayerSettings _playerSettings;
    private readonly Transform _transform;

    private List<Vector3> _offsets;

    public CharacterSlopeHandler(PlayerSettings playerSettings, Transform transform)
    {
        _playerSettings = playerSettings ? playerSettings : throw new ArgumentNullException(nameof(playerSettings));
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));

        _offsets = new List<Vector3>
        {
            new Vector3(0, playerSettings.RayHeidthOffset, 0),
            new Vector3(playerSettings.RayWidthOffset, playerSettings.RayHeidthOffset, 0),
            new Vector3(-playerSettings.RayWidthOffset, playerSettings.RayHeidthOffset, 0),
            new Vector3(0, playerSettings.RayHeidthOffset, playerSettings.RayWidthOffset),
            new Vector3(0, playerSettings.RayHeidthOffset, -playerSettings.RayWidthOffset)
        };
    }

    public Vector3 GetDirectionAlongSurface(Vector3 direction)
    {
        foreach (var offset in _offsets)
        {
            Vector3 origin = _transform.position + _transform.rotation * offset;
        
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _playerSettings.RayDistance
                , Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return Vector3.ProjectOnPlane(direction, hit.normal).normalized;
            }
        }
        
        return direction;
    }
}
