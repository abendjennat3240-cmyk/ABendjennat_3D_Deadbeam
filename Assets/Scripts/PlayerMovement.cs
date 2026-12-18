
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public Transform playerCamera;
    private CharacterController controller;
    private float verticalRotation = 0f;
    private float gravity = -9.81f;
    private float verticalVelocity = 0f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (controller == null) {
            return;
        }
        // mouse look around
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        if (playerCamera != null) {
            verticalRotation -= mouseY;
            verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);
            playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
        // read horz and vert movement input from WASD or arrow keys
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // normalize movement to prevent faster diagonal movement
        Vector3 movement = (transform.right * horizontal + transform.forward * vertical).normalized;
        if (controller.isGrounded && verticalVelocity < 0f) {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 finalMovement = movement * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(finalMovement * moveSpeed * Time.deltaTime);
    }
}
