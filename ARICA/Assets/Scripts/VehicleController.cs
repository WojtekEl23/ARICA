using UnityEngine;
using System.Collections;

public class VehicleController : MonoBehaviour
{
    private Vector3[] waypoints;
    private int currentWaypoint = 0;
    public float speed = 0.08f;  // Lowered speed for slower movement
    public float rotationSpeed = 5f;  // Adjust rotation speed
    public float heightOffset = 0.7f;

    void Start()
    {
        // Move square path to the opposite quadrant (2.0, 0, 1.5)
        float centerX = 1.2f;  // Shift the square a bit to the right
        float centerZ = 1.5f;
        float halfSize = 0.125f; // Reduced size (half the length of one side of the square)

        waypoints = new Vector3[4]
        {
        new Vector3(centerX + halfSize, heightOffset, centerZ + halfSize), // Top-right
        new Vector3(centerX + halfSize, heightOffset, centerZ - halfSize), // Bottom-right
        new Vector3(centerX - halfSize, heightOffset, centerZ - halfSize), // Bottom-left
        new Vector3(centerX - halfSize, heightOffset, centerZ + halfSize)  // Top-left
        };

        transform.position = waypoints[0];
        transform.LookAt(waypoints[1]);
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Movement
        transform.position = Vector3.MoveTowards(
            transform.position,
            waypoints[currentWaypoint],
            speed * Time.deltaTime
        );

        // Rotation only when moving toward next waypoint
        if (Vector3.Distance(transform.position, waypoints[currentWaypoint]) > 0.1f)
        {
            Vector3 direction = (waypoints[currentWaypoint] - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        // Waypoint check
        if (Vector3.Distance(transform.position, waypoints[currentWaypoint]) < 0.1f)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
    }

    void OnDrawGizmos()
    {
        if (waypoints == null) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            Gizmos.DrawSphere(waypoints[i], 0.05f); // Make spheres smaller
            Gizmos.DrawLine(waypoints[i], waypoints[(i + 1) % waypoints.Length]);
        }
    }
}