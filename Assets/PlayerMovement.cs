using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float sprintSpeed = 20f;

    [Header("Camera Settings")]
    public Transform cameraTransform;
    public float mouseSensitivity = 100f;
    public float verticalLookLimit = 90f;

    private float xRotation = 0f;

    void Start()
    {
        // Lock mouse to the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CameraLook();
        PlayerMovementInput();

        // Press Escape to unlock the mouse
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Click to lock the mouse again
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void CameraLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotate camera up and down
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLookLimit, verticalLookLimit);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate player left and right
        transform.Rotate(Vector3.up * mouseX);
    }

    void PlayerMovementInput()
    {
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

        // WASD movement
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Move relative to where the player is looking
        Vector3 movement = transform.forward * vertical
                         + transform.right * horizontal;

        // Fly up and down
        if (Input.GetKey(KeyCode.Space))
        {
            movement += Vector3.up;
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            movement += Vector3.down;
        }

        // Normalize so diagonal movement isn't faster
        movement = movement.normalized;

        transform.position += movement * currentSpeed * Time.deltaTime;
    }
}