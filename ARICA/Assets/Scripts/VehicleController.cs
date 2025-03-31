using UnityEngine;
using System.Collections;

public class VehicleController : MonoBehaviour
{
    private Vector3[] waypoints;
    private int currentWaypoint = 0;
    public float speed = 0.08f;
    public float rotationSpeed = 5f;
    public float heightOffset = 0.7f;

    void Start()
    {

        float centerX = 1.2f;
        float centerZ = 1.5f;
        float halfSize = 0.125f;

        waypoints = new Vector3[4]
        {
        new Vector3(centerX + halfSize, heightOffset, centerZ + halfSize),
        new Vector3(centerX + halfSize, heightOffset, centerZ - halfSize),
        new Vector3(centerX - halfSize, heightOffset, centerZ - halfSize),
        new Vector3(centerX - halfSize, heightOffset, centerZ + halfSize)
        };

        transform.position = waypoints[0];
        transform.LookAt(waypoints[1]);
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;


        transform.position = Vector3.MoveTowards(
            transform.position,
            waypoints[currentWaypoint],
            speed * Time.deltaTime
        );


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
            Gizmos.DrawSphere(waypoints[i], 0.05f);
            Gizmos.DrawLine(waypoints[i], waypoints[(i + 1) % waypoints.Length]);
        }
    }
}
