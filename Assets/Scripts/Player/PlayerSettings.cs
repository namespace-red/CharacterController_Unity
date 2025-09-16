using UnityEngine;

public class PlayerSettings : MonoBehaviour
{
    [Header("Movement")]
    [field: SerializeField, Min(0)] public float Speed = 10f;
    [field: SerializeField, Min(0)] public float StrafeSpeed = 7f;
    [field: SerializeField, Min(0)] public float Downforce = 0.1f;
    [field: SerializeField, Min(0)] public float GravityFactor = 1f;

    [Header("Ground Checker")]
    [field: SerializeField] public float GroundRaysHeidthOffset = 0.05f;
    [field: SerializeField, Min(0)] public float GroundRaysWidthOffset = 0.45f;
    [field: SerializeField, Min(0)] public float GroundRaysLength = 0.1f;

    [Header("Rotation")]
    [field: SerializeField, Min(0)] public float HorizontalSensitivity = 5f;
    [field: SerializeField, Min(0)] public float VerticalSensitivity = 3f;
    [field: SerializeField] public float MinVerticalAngle = -30f;
    [field: SerializeField] public float MaxVerticalAngle = 30f;
}
