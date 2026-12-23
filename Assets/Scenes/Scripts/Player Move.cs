using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    //References
    private InputAction moveAction;
    private InputAction jumpAction;
    public Rigidbody rb; //set this in the inspector 
    
    //Tuneable variables
    public float moveForce = 15f;
    public float jumpForce = 5f;
    public float maxSpeed = 5f;

     // Jump control
    private bool isGrounded = true;


    void Start()
    {
        //get the references to the player actions from the InputSystem
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        
        //if the rigidbody is not set,
        //set it to the rigidbody component on the same gameobject that this script is attached to
        if(rb == null) rb = GetComponent<Rigidbody>();
    }

     void Update()
    {
        //read the player input 
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        
        //move the object by adding force to the ball to its rigidbody 
        rb.AddForce(moveInput * moveForce);
        
        //make sure the ball doesn't move faster than maxSpeed
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);

        // Jump only when SPACE is pressed
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }

    }

    void Jump()
    {
        // Apply upward impulse
        GetComponent<Rigidbody>().AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
        // Prevent another jump until landing
        isGrounded = false;

    }

    void OnCollisionEnter(Collision collision)
    {
        // Allow jumping again when touching the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}