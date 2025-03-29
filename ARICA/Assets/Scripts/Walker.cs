using UnityEngine;

public class Walker : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 0.05f;
    public float turnSpeed = 5f;

    private int currentTargetIndex = 0;
    private int direction = 1; // 1 = forward, -1 = backward

    void Update()
    {
        if (waypoints.Length < 2) return;

        Transform target = waypoints[currentTargetIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        Vector3 directionToTarget = (target.position - transform.position).normalized;
        if (directionToTarget.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);
        }

        // When reaching a waypoint
        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            currentTargetIndex += direction;

            if (currentTargetIndex >= waypoints.Length)
            {
                currentTargetIndex = waypoints.Length - 2;
                direction = -1;
            }
            else if (currentTargetIndex < 0)
            {
                currentTargetIndex = 1;
                direction = 1;
            }
        }
    }
}
