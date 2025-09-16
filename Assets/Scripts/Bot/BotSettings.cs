using UnityEngine;

public class BotSettings : MonoBehaviour
{
    [Header("Movement")]
    [field: SerializeField, Min(0)] public float Speed = 8f;
    [field: SerializeField, Min(0)] public float SlopeLimit = 28f;
    
    [Header("Ground Checker")]
    [field: SerializeField] public float GroundRaysHeidthOffset = 0.05f;
    [field: SerializeField, Min(0)] public float GroundRaysWidthOffset = 0.45f;
    [field: SerializeField, Min(0)] public float GroundRaysLength = 0.1f;

    [Header("Step")]
    [field: SerializeField, Min(0)] public float StepOffset = 0.2f;
    [field: SerializeField] public Vector3 StepRayOffset;
    [field: SerializeField, Min(0)] public float StepRayLength = 0.3f;
    
    [Header("Target")]
    [field: SerializeField, Min(0)] public float TargetInaccuracy = 2f;
}
