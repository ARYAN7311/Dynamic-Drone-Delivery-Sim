using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class DroneController : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform basePosition;
    public List<Transform> pickupPoints = new List<Transform>();
    public List<Transform> deliveryZones = new List<Transform>();

    [Header("Settings")]
    public float hoverHeight = 3f;
    public bool autoAssignNewDeliveries = true;
    public float obstacleDetectionRadius = 10f;  

    [Header("Components")]
    public PackageDropper dropper;
    public GameObject packageVisual;

    private NavMeshAgent agent;
    private DroneState currentState = DroneState.Idle;
    private bool hasPackage = false;
    private Queue<DeliveryTask> deliveryQueue = new Queue<DeliveryTask>();
    private DeliveryTask currentTask;

    private enum DroneState
    {
        Idle,
        MovingToPickup,
        PickingUp,
        MovingToDelivery,
        Delivering,
        ReturningToBase
    }

    private struct DeliveryTask
    {
        public Transform pickupPoint;
        public Transform deliveryZone;
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateUpAxis = false;
        agent.updateRotation = false;

        transform.position = new Vector3(transform.position.x, hoverHeight, transform.position.z);
        UpdatePackageVisual();

        agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        agent.avoidancePriority = Random.Range(30, 60); 
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.y = hoverHeight;
        transform.position = pos;

        DetectNearbyObstacles();

        HandleStates();
        HandleInput();
    }

    private void HandleStates()
    {
        switch (currentState)
        {
            case DroneState.MovingToPickup:
                if (ReachedDestination())
                    StartCoroutine(PickUpPackage());
                break;

            case DroneState.MovingToDelivery:
                if (ReachedDestination())
                    StartCoroutine(DeliverPackage());
                break;

            case DroneState.ReturningToBase:
                if (ReachedDestination())
                    CompleteReturn();
                break;

            case DroneState.Idle:
                if (deliveryQueue.Count > 0 && autoAssignNewDeliveries)
                {
                    currentTask = deliveryQueue.Dequeue();
                    StartDelivery(currentTask);
                }
                break;
        }
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.T) && currentState == DroneState.Idle)
        {
            StartRandomDelivery();
        }
        else if (Input.GetKeyDown(KeyCode.R) && currentState != DroneState.Idle && currentState != DroneState.ReturningToBase)
        {
            ReturnToBase();
        }
    }

    private bool ReachedDestination()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    private void UpdatePackageVisual()
    {
        if (packageVisual != null)
        {
            packageVisual.SetActive(hasPackage);
        }
    }

    public void AddDeliveryTask(int pickupIndex, int deliveryIndex)
    {
        if (IsValidIndex(pickupIndex, deliveryIndex))
        {
            deliveryQueue.Enqueue(new DeliveryTask
            {
                pickupPoint = pickupPoints[pickupIndex],
                deliveryZone = deliveryZones[deliveryIndex]
            });
            Debug.Log($"Added delivery: Pickup {pickupIndex}  Delivery {deliveryIndex}");
        }
    }

    private bool IsValidIndex(int pickupIndex, int deliveryIndex)
    {
        return pickupIndex >= 0 && pickupIndex < pickupPoints.Count &&
               deliveryIndex >= 0 && deliveryIndex < deliveryZones.Count;
    }

    public void StartRandomDelivery()
    {
        if (pickupPoints.Count > 0 && deliveryZones.Count > 0)
        {
            AddDeliveryTask(
                Random.Range(0, pickupPoints.Count),
                Random.Range(0, deliveryZones.Count)
            );
        }
    }

    private void StartDelivery(DeliveryTask task)
    {
        currentTask = task;
        currentState = DroneState.MovingToPickup;
        agent.SetDestination(GetHoverPosition(task.pickupPoint.position));
        Debug.Log($"Moving to pickup: {task.pickupPoint.name}");
    }

    private Vector3 GetHoverPosition(Vector3 position)
    {
        return new Vector3(position.x, hoverHeight, position.z);
    }

    private IEnumerator PickUpPackage()
    {
        currentState = DroneState.PickingUp;
        Debug.Log("Picking up package...");

        yield return new WaitForSeconds(1f);

        hasPackage = true;
        UpdatePackageVisual();

        currentState = DroneState.MovingToDelivery;
        agent.SetDestination(GetHoverPosition(currentTask.deliveryZone.position));
        Debug.Log($"Moving to delivery: {currentTask.deliveryZone.name}");
    }

    private IEnumerator DeliverPackage()
    {
        currentState = DroneState.Delivering;
        Debug.Log($"Preparing to drop at {currentTask.deliveryZone.name}...");

        yield return new WaitForSeconds(2f);

        if (agent.velocity.magnitude < 0.01f)
        {
            dropper.DropPackage(currentTask.deliveryZone.position);
            hasPackage = false;
            UpdatePackageVisual();
            Debug.Log($"Package delivered at {currentTask.deliveryZone.name}");
        }

        ReturnToBase();
    }

    private void ReturnToBase()
    {
        currentState = DroneState.ReturningToBase;
        agent.SetDestination(GetHoverPosition(basePosition.position));
        Debug.Log("Returning to base");
    }

    private void CompleteReturn()
    {
        currentState = DroneState.Idle;
        Debug.Log("Mission complete at base");
    }

    void DetectNearbyObstacles()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, obstacleDetectionRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Obstacle"))
            {
                ForceReplan();
                break;
            }
        }
    }

    void ForceReplan()
    {
        if (agent.pathStatus == NavMeshPathStatus.PathComplete || agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            agent.SetDestination(agent.destination);
        }
    }

    
}
