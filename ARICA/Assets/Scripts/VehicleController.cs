using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class VehicleController : MonoBehaviour
{
    public Transform[] waypoints;
    private int currentWaypointIndex = 0;
    public float speed = 1.5f;
    public Button toggleButton;
    private bool isMoving = false;

    void Start()
    {
        toggleButton.onClick.AddListener(ToggleMovement);
    }

    void Update()
    {
        if (isMoving)
        {
            MoveVehicle();
        }
    }

 void MoveVehicle()
{
    if (waypoints.Length == 0) return;

    Transform targetWaypoint = waypoints[currentWaypointIndex];

    // Move towards the current waypoint
    transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

    // Get direction to next waypoint
    Vector3 direction = targetWaypoint.position - transform.position;
    direction.y = 0; // Keep Y-axis stable to prevent spinning

    // Only rotate if there's a significant direction change
    if (direction.magnitude > 0.1f)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 3f); // Smooth turn
    }

    // Check if the vehicle reached the waypoint
    if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
    {
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }
}


    public void ToggleMovement()
    {
        isMoving = !isMoving;
    }
}