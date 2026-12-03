using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    [SerializeField] public float mouseSensitivity = 0.15f;

    [Header("Controller Settings")]
    [SerializeField] public float controllerSensitivity = 150f;

    public Transform cam;

    private UnityEngine.InputSystem.PlayerInput playerInput;
    private InputAction lookAction;
    private float xRotation = 0f;

    void Awake()
    {
        playerInput = GetComponent<UnityEngine.InputSystem.PlayerInput>();
        lookAction = playerInput.actions["Look"];
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector2 look = lookAction.ReadValue<Vector2>();
        if (look == Vector2.zero) return;

        bool usingController = lookAction.activeControl != null &&
                               lookAction.activeControl.device is Gamepad;

        float yaw, pitch;

        if (usingController)
        {
            yaw = look.x * controllerSensitivity * Time.deltaTime;
            pitch = look.y * controllerSensitivity * Time.deltaTime;
        }
        else
        {
            yaw = look.x * mouseSensitivity;
            pitch = look.y * mouseSensitivity;
        }

        xRotation = Mathf.Clamp(xRotation - pitch, -90f, 90f);
        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * yaw);
    }
}