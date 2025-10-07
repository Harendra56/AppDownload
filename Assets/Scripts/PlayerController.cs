using UnityEngine;

// This script requires a CharacterController component on the same GameObject.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The speed at which the player moves horizontally.")]
    public float movementSpeed = 5f;

    [Tooltip("The speed at which the player flies up or down.")]
    public float flySpeed = 3f;

    [Header("Object References")]
    [Tooltip("Reference to the joystick used for movement. Assign this from the editor.")]
    public Joystick joystick; // Assuming you are using a standard Joystick asset

    private CharacterController controller;
    private Vector3 playerVelocity;

    private void Start()
    {
        // Get the CharacterController component attached to this GameObject
        controller = GetComponent<CharacterController>();

        if (joystick == null)
        {
            Debug.LogError("Joystick not assigned in the PlayerController script. Please assign it in the Inspector.");
        }
    }

    void Update()
    {
        // Grounded check (CharacterController's isGrounded is used here)
        // In a flying game, this might behave differently. For now, we assume gravity is minimal or managed elsewhere.
        // If the player is on the ground and velocity is negative, reset it.
        if (controller.isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        HandleMovement();
    }

    private void HandleMovement()
    {
        if (joystick == null) return;

        // Get input from the joystick
        float horizontalInput = joystick.Horizontal;
        float verticalInput = joystick.Vertical;

        // Create a movement vector based on the joystick input
        Vector3 move = transform.right * horizontalInput + transform.forward * verticalInput;

        // Apply the movement speed
        controller.Move(move * movementSpeed * Time.deltaTime);
    }

    // Public method to be called by a UI button for flying up
    public void FlyUp()
    {
        playerVelocity.y = flySpeed;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    // Public method to be called by a UI button for flying down
    public void FlyDown()
    {
        playerVelocity.y = -flySpeed;
        controller.Move(playerVelocity * Time.deltaTime);
    }
}