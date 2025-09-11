using System;
using UnityEngine;

public class UserInput : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);
    private const string Vertical = nameof(Vertical);
    private const string Jump = nameof(Jump);
    private const string MouseX = "Mouse X";
    private const string MouseY = "Mouse Y";

    public float HorizontalInput => Input.GetAxisRaw(Horizontal);
    public float VerticalInput => Input.GetAxisRaw(Vertical);
    public float MouseXInput => Input.GetAxisRaw(MouseX);
    public float MouseYInput => Input.GetAxisRaw(MouseY);
    
    public event Action JumpPressed;
    
    private void Update()
    {
        if (Input.GetButtonDown(Jump))
            JumpPressed?.Invoke();
    }
}
