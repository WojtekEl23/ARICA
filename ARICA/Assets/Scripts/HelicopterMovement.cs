using UnityEngine;

public class HelicopterMovement : MonoBehaviour
{
    public float speed = 1.2f;  
    public float rotationSpeed = 5f;  
    public float altitude = 0.8f;  
    public float moveRange = 0.5f;  

    private Vector3 targetPosition;  

    void Start()
    {
        
        transform.position = new Vector3(0, altitude, 0);

       
        targetPosition = GetRandomPosition();
    }

    void Update()
    {
      
        MoveHelicopter();

        
        RotateHelicopter();

        
        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            targetPosition = GetRandomPosition();
        }
    }

    void MoveHelicopter()
    {
      
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    void RotateHelicopter()
    {
        
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    Vector3 GetRandomPosition()
    {
        
        float x = Random.Range(-moveRange, moveRange);
        float z = Random.Range(-moveRange, moveRange);
        return new Vector3(x, altitude, z);  
    }
}