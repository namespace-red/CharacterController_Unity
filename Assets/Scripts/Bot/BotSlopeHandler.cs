using System;
using System.Collections.Generic;
using UnityEngine;

public class BotSlopeHandler : ISlopable
{
    private readonly BotSettings _settings;
    private readonly Transform _transform;
    private readonly List<Vector3> _offsets;

    public BotSlopeHandler(BotSettings botSettings, Transform transform)
    {
        _settings = botSettings ? botSettings : throw new ArgumentNullException(nameof(botSettings));
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));

        _offsets = new List<Vector3>
        {
            new Vector3(0, botSettings.GroundRaysHeidthOffset, botSettings.GroundRaysWidthOffset),
            new Vector3(0, botSettings.GroundRaysHeidthOffset, 0),
            new Vector3(botSettings.GroundRaysWidthOffset, botSettings.GroundRaysHeidthOffset, 0),
            new Vector3(-botSettings.GroundRaysWidthOffset, botSettings.GroundRaysHeidthOffset, 0),
            new Vector3(0, botSettings.GroundRaysHeidthOffset, -botSettings.GroundRaysWidthOffset)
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
                Vector3 surfaceNormal = hit.normal;
                float slopeAngle = Vector3.Angle(surfaceNormal, Vector3.up);

                if (slopeAngle > _settings.SlopeLimit)
                {
                    bool isDirectionUp = Vector3.Dot(surfaceNormal, direction) < 0 ;
                    
                    if (isDirectionUp)
                        return Vector3.zero;
                }

                return Vector3.ProjectOnPlane(direction, surfaceNormal).normalized;
            }
        }
        
        return direction;
    }
}
