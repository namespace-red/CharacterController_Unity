using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSlopeHandler : ISlopable
{
    private readonly PlayerSettings _settings;
    private readonly Transform _transform;
    private readonly List<Vector3> _offsets;

    public PlayerSlopeHandler(PlayerSettings playerSettings, Transform transform)
    {
        _settings = playerSettings ? playerSettings : throw new ArgumentNullException(nameof(playerSettings));
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));

        _offsets = new List<Vector3>
        {
            new Vector3(0, playerSettings.GroundRaysHeidthOffset, playerSettings.GroundRaysWidthOffset),
            new Vector3(0, playerSettings.GroundRaysHeidthOffset, 0),
            new Vector3(playerSettings.GroundRaysWidthOffset, playerSettings.GroundRaysHeidthOffset, 0),
            new Vector3(-playerSettings.GroundRaysWidthOffset, playerSettings.GroundRaysHeidthOffset, 0),
            new Vector3(0, playerSettings.GroundRaysHeidthOffset, -playerSettings.GroundRaysWidthOffset)
        };
    }

    public Vector3 GetDirectionAlongSurface(Vector3 direction)
    {
        foreach (var offset in _offsets)
        {
            Vector3 origin = _transform.position + _transform.rotation * offset;
        
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _settings.GroundRaysLength
                , Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return Vector3.ProjectOnPlane(direction, hit.normal).normalized;
            }
        }
        
        return direction;
    }
}
