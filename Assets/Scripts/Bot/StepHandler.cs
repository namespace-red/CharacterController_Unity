using System;
using UnityEngine;

public class StepHandler
{
    private readonly BotSettings _settings;
    private readonly Transform _transform;

    public StepHandler(BotSettings settings, Transform transform)
    {
        _settings = settings ? settings : throw new ArgumentNullException(nameof(settings));
        _transform = transform ? transform : throw new ArgumentNullException(nameof(transform));
    }

    public bool IsThereStepForward(Vector3 direction)
    {
        Vector3 origin = _transform.position + _transform.rotation * _settings.StepRayOffset;
        
        if (Physics.Raycast(origin, direction, _settings.StepRayLength, Physics.DefaultRaycastLayers
            , QueryTriggerInteraction.Ignore))
        {
            Vector3 upperOrigin = origin + Vector3.up * _settings.StepOffset;
            
            if (Physics.Raycast(upperOrigin, _transform.forward, _settings.StepRayLength
                , Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) == false)
            {
                return true;
            }
        }

        return false;
    }
}
