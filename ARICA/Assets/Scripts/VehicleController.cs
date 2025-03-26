using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class VehicleController : MonoBehaviour
{
    public Transform[] waypoints;
    private int currentWaypointIndex = 0;
    public float speed = 5f;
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
        transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);
        transform.LookAt(targetWaypoint);

        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.5f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    public void ToggleMovement()
    {
        isMoving = !isMoving;
    }
}
