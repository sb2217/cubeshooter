using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 0.15f;

    CharacterController player;
    Vector2 move;
    Vector2 look;

    float xRotation;

    void Start()
    {
        player = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver)
            return;

        Vector3 movement =
            transform.forward * move.y +
            transform.right * move.x;

        player.Move(movement * moveSpeed * Time.deltaTime);

        float mouseX = look.x * mouseSensitivity;
        float mouseY = look.y * mouseSensitivity;

        transform.Rotate(0, mouseX, 0);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80, 80);

        transform.localRotation =
            Quaternion.Euler(xRotation, transform.eulerAngles.y, 0);
    }

    public void MoveInput(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public void LookInput(InputAction.CallbackContext context)
    {
        look = context.ReadValue<Vector2>();
    }
}