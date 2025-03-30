using UnityEngine;
using System.Collections;

public class VehicleController : MonoBehaviour
{
    private Vector3[] waypoints;
    private int currentWaypoint = 0;
    public float speed = 1.2f;
    public float heightOffset = -0.7f;

    void Start()
    {
        float leftBoundary = -0.8f;
        float rightBoundary = 0.4f;

        waypoints = new Vector3[]
        {
            new Vector3(leftBoundary, heightOffset, 0f),
            new Vector3(rightBoundary, heightOffset, 0f)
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
        Debug.Log("Current Position: " + transform.position);
        if (Vector3.Distance(transform.position, waypoints[currentWaypoint]) < 0.01f)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            transform.LookAt(waypoints[currentWaypoint]);
        }
    }
}
