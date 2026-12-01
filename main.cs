using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public Transform cameraTarget; // The target the FPP camera follows (e.g., a Ghost Box)
    private Rigidbody rb;
    private Vector3 speed = Vector3.zero;
    private float turnSpeed = 200f;

    // Inputs
    private float steeringInput = 0f;
    private float gasInput = 0f;

    // The "Ghost" box that shows where the car is pointing (for FPP)
    public GameObject ghostBox;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevents rolling physics, keeps it like a 2D vehicle on 3D roads
        rb.velocity = Vector3.forward * 5f; // Initial speed

        if (ghostBox != null) GhostBoxUpdate();
    }

    void Update()
    {
        // Handle Inputs (WASD or Arrow Keys)
        gasInput = Input.GetAxis("Vertical");
        steeringInput = Input.GetAxis("Horizontal");

        ApplyVehiclePhysics();
    }

    void ApplyVehiclePhysics()
    {
        // Calculate speed magnitude based on input
        float maxSpeed = 15f;
        float currentSpeed = rb.velocity.magnitude;

        if (gasInput > 0 && currentSpeed < maxSpeed)
        {
            rb.AddForce(Vector3.forward * (gasInput * 20f), ForceMode.Impulse);
        }
        else if (gasInput < 0)
        {
            rb.AddForce(-Vector3.forward * (Math.Abs(gasInput) * 20f), ForceMode.Impulse);
        }

        // Rotate based on steering input
        float direction = Vector3.SignedAngle(rb.velocity, transform.forward);

        if (!Vector3.zero.Equals(rb.velocity))
        {
            rb.RotateAround(cameraTarget.position, transform.rotation, -direction * turnSpeed * 0.01f);
        }

        // Collision Logic: If you hit a wall, reverse slightly (simulates sliding)
        Collider[] colliders = physics.gravityCollisions;
        if (colliders != null && colliders.Length > 0 && currentSpeed > 5f)
        {
            rb.velocity *= 0.8f; // Slow down when hitting wall
        }

        GhostBoxUpdate();
    }

    void GhostBoxUpdate()
    {
        // Update the Ghost Box to match Car Orientation but frozen in physics space
        ghostBox.transform.position = rb.velocity.normalized * 20f + rb.position;
    }
}
