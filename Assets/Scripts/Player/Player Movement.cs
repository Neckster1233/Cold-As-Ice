using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    
    // Set the movement speed of the player
    public float moveSpeed = 3f;
    
    // Set the sprint speed of the player
    public float sprintSpeed = 10f;
    
    // Set the gravity value for the player
    public float gravity = -20f;
    
    // Set the jump height for the player
    public float jumpHeight = 3f;
    
    // Store the player's vertical velocity for jumping and falling
    private Vector3 velocity;
    
    // Set the mouse sensitivity for looking around
    public float mouseSensitivity = 500f;
    
    // Keep track of player looking up and down
    private float xRotation = 0f;
    
    void Start()
    {
        // Get the CharacterController component attached to the player
        controller = GetComponent<CharacterController>();
        
        // Lock the cursor to the center of the screen and make it invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        //Reset Camera rotation to 0
        xRotation = 0f;
        Camera.main.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }
    void Update()
    {
        // Get the mouse input for looking around
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        //Rotate player left and right based on mouse input
        transform.Rotate(Vector3.up * mouseX);
        
        //Rotate Camera up down
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        
        //Apply up down rotation to the camera
        Camera.main.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        // Check if player is on the ground
        bool isGrounded = controller.isGrounded;
        
        // if player is on the ground and not jumping apply negative gravity to keep the player grounded
        if (isGrounded && velocity.y < 0)
        {
            // Reset the vertical velocity when the player is on the ground
            velocity.y = -2f;
        }
        
        // Get the input from the player for horizontal and vertical movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        // Calculate the movement vector based on the input and the player's orientation
        Vector3 movement = transform.right * x + transform.forward * z;
        
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
        
        // Move the player using the CharacterController component
        controller.Move(movement * currentSpeed * Time.deltaTime);
        
        // Jumping logic: if the player presses the jump button and is on the ground, apply an upward velocity to make the player jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        // Apply gravity to the player's vertical velocity
        velocity.y += gravity * Time.deltaTime;
        
        // Move the player based on the calculated velocity
        controller.Move(velocity * Time.deltaTime);
    }
}
