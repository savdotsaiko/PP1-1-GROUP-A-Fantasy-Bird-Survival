using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;
    public float forwardSpeed = 3f;
    public float turnSpeed = 60f;
    public float diveForce = 10f;
    public float glideGravityScale = 0.3f;

    private Rigidbody rb;
    private float baseGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        baseGravity = Physics.gravity.y;
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        // Flap upward
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z); // reset vertical
            rb.AddForce(Vector3.up * flapStrength, ForceMode.VelocityChange);
            rb.AddForce(transform.forward * 1.5f, ForceMode.VelocityChange); // slight forward kick
        }

        // Smooth forward motion
        rb.AddForce(transform.forward * forwardSpeed * Time.deltaTime, ForceMode.Acceleration);

        // Turn left/right
        float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;
        transform.Rotate(0, turn, 0);

        // Pitch control (W/S)
        float pitch = 0;
        if (Input.GetKeyDown(KeyCode.W))
        {
            forwardSpeed *= 1.5f;
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            forwardSpeed = 1000f;
            pitch = 0;
        }
        if (Input.GetKey(KeyCode.W))
        {
            pitch = 0.3f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            pitch = -1;
        }
        transform.Rotate(pitch * turnSpeed * 0.5f * Time.deltaTime, 0, 0);

        // Dive (Shift)
        if (Input.GetKey(KeyCode.LeftShift))
        {
            rb.AddForce(transform.forward * diveForce, ForceMode.Acceleration);
            rb.AddForce(Vector3.down * diveForce * 0.5f, ForceMode.Acceleration);
        }
    }
}
