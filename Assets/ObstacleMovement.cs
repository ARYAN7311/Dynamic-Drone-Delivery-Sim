using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public Vector3 startPosition;      
    public Vector3 moveDirection = Vector3.forward; 
    public float speed = 0.5f;         
    public float moveDistance = 5f;    

    private Vector3 targetPosition;

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + moveDirection * moveDistance;
    }

    void Update()
    {
        MoveObstacle();
    }

    private void MoveObstacle()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (transform.position == targetPosition)
        {
            moveDirection = -moveDirection;
            targetPosition = startPosition + moveDirection * moveDistance;
        }
    }
}
