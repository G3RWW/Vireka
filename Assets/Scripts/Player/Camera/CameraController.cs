using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;          // player root
    public Transform pivot;           // optional (head). if null -> target

    [Header("Offsets")]
    public float distance = 4f;
    public float height = 1.6f;

    [Header("Angles")]
    public float sensitivity = 0.08f; // for <Mouse>/delta
    public float minPitch = -30f;
    public float maxPitch = 70f;

    [Header("Input System")]
    public InputActionReference lookAction; // Value/Vector2, bind to <Mouse>/delta

    float yaw;
    float pitch;

    void OnEnable()
    {
        if (lookAction) lookAction.action.Enable();
    }

    void OnDisable()
    {
        if (lookAction) lookAction.action.Disable();
    }

    void Update()
    {
        // Only lock when Game view is focused (mouse captured)
        if (Application.isFocused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        Transform p = pivot ? pivot : target;

        // read mouse delta
        Vector2 look = lookAction ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;

        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 pivotPos = p.position + Vector3.up * height;
        transform.position = pivotPos - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}
