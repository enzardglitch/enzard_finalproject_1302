using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camea : MonoBehaviour
{
    float rotationX = 0;
    float rotationY = 0;

    public static float mouseSensitivity = 0.1f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        rotationX += mouseDelta.y * mouseSensitivity;
        rotationY += mouseDelta.x * mouseSensitivity;
        transform.localEulerAngles = new Vector3(-rotationX, rotationY, 0);
    }
}
