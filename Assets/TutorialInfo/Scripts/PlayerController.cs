using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        // Get input from WASD keys
        float moveX = 0;
        float moveZ = 0;

        if (Input.GetKey(KeyCode.W))  // W key - move up
        {
            moveZ = 1;
        }
        if (Input.GetKey(KeyCode.S))  // S key - move down
        {
            moveZ = -1;
        }
        if (Input.GetKey(KeyCode.A))  // A key - move left
        {
            moveX = -1;
        }
        if (Input.GetKey(KeyCode.D))  // D key - move right
        {
            moveX = 1;
        }

        // Move the object
        Vector3 movement = new Vector3(moveX, 0, moveZ);
        transform.position += movement * moveSpeed * Time.deltaTime;

        // Rotate to face movement direction
        if (movement != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(movement) * Quaternion.Euler(0, -90, 0);
        }

    }
}
/*
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    
    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        // Freeze rotation so the object doesn't tip over when hitting things
        rb.freezeRotation = true;
    }
    
    void Update()
    {
        // Get input from WASD keys
        float moveX = 0;
        float moveZ = 0;
        
        if (Input.GetKey(KeyCode.W))  // W key - move up
        {
            moveZ = 1;
        }
        if (Input.GetKey(KeyCode.S))  // S key - move down
        {
            moveZ = -1;
        }
        if (Input.GetKey(KeyCode.A))  // A key - move left
        {
            moveX = -1;
        }
        if (Input.GetKey(KeyCode.D))  // D key - move right
        {
            moveX = 1;
        }
        
        // Move the object using Rigidbody
        Vector3 movement = new Vector3(moveX, 0, moveZ);
        rb.velocity = new Vector3(movement.x * moveSpeed, rb.velocity.y, movement.z * moveSpeed);
        
        // Rotate to face movement direction
        if (movement != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(movement);
        }
    }
}
*/