using UnityEngine;

public class HelicopterMovement : MonoBehaviour
{
    public float speed = 1.2f;  // Speed of movement
    public float rotationSpeed = 5f;  // Speed of rotation
    public float altitude = 0.8f;  // Fixed flying height
    public float moveRange = 0.5f;  // Movement range (keep small to stay near center)

    private Vector3 targetPosition;  // Target position for movement

    void Start()
    {
        // Start the helicopter at the exact center of the default plane (0, altitude, 0)
        transform.position = new Vector3(0, altitude, 0);

        // Set the first random target position near the center
        targetPosition = GetRandomPosition();
    }

    void Update()
    {
        // Move the helicopter towards the target position
        MoveHelicopter();

        // Rotate for a realistic effect
        RotateHelicopter();

        // If it reaches the target, set a new random position
        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            targetPosition = GetRandomPosition();
        }
    }

    void MoveHelicopter()
    {
        // Move towards the target smoothly
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    void RotateHelicopter()
    {
        // Rotate smoothly in the Y-axis (adjust as needed)
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    Vector3 GetRandomPosition()
    {
        // Generate random positions close to the center (avoid flying too far)
        float x = Random.Range(-moveRange, moveRange);
        float z = Random.Range(-moveRange, moveRange);
        return new Vector3(x, altitude, z);  // Keep altitude fixed
    }
}