using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DroneAIManager : MonoBehaviour
{
    public event System.Action OnPathReplan;

    [Header("Core References")]
    public DroneController droneController;
    private NavMeshAgent agent;

    [Header("AI Settings")]
    [Tooltip("How often (in seconds) to check and replan the path.")]
    public float replanInterval = 5f;

    [Tooltip("Distance threshold to consider drone 'stuck'.")]
    public float stuckThreshold = 1.0f;

    [Tooltip("Minimum distance moved before confirming progress.")]
    public float progressCheckInterval = 2.5f;

    private Vector3 lastPosition;
    private float replanTimer;
    private float progressTimer;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (droneController == null)
        {
            droneController = GetComponent<DroneController>();
            if (droneController == null)
            {
                Debug.LogError("[DroneAIManager] DroneController not found!");
                enabled = false;
                return;
            }
        }

        lastPosition = transform.position;
    }

    private void Update()
    {
        if (!agent.enabled || agent.pathPending)
            return;

        replanTimer += Time.deltaTime;
        progressTimer += Time.deltaTime;

        if (progressTimer >= progressCheckInterval)
        {
            float moved = Vector3.Distance(transform.position, lastPosition);
            if (moved < stuckThreshold)
            {
                Debug.LogWarning("[DroneAIManager] Drone might be stuck — recalculating path.");
                RecalculateBestPath(); 
            }
            lastPosition = transform.position;
            progressTimer = 0f;
        }

        if (replanTimer >= replanInterval)
        {
            if (NeedsReplan())
            {
                Debug.Log("[DroneAIManager] Path re-evaluated.");
                RecalculateBestPath(); 
            }
            replanTimer = 0f;
        }
    }

    private bool NeedsReplan()
    {
        if (!agent.hasPath) return true;

        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origin, transform.forward, out hit, 5f))
        {
            if (hit.collider.CompareTag("Obstacle"))
                return true;
        }

        return false;
    }

    private void RecalculateBestPath()
    {
    if (agent == null || !agent.enabled || agent.destination == Vector3.zero)
        return;

    Vector3 lockedDestination = agent.destination; // keep exact final target
    NavMeshPath bestPath = new NavMeshPath();

    if (agent.CalculatePath(lockedDestination, bestPath))
        {
        if (bestPath.status == NavMeshPathStatus.PathComplete)
            {
            float oldLength = agent.hasPath ? CalculatePathLength(agent.path) : Mathf.Infinity;
            float newLength = CalculatePathLength(bestPath);

            if (newLength + 0.5f < oldLength) 
                {
                agent.SetPath(bestPath);
                OnPathReplan?.Invoke();
                }
            }
        }
    }


    private float CalculatePathLength(NavMeshPath path)
    {
        if (path.corners.Length < 2) return Mathf.Infinity;
        float dist = 0f;
        for (int i = 1; i < path.corners.Length; i++)
        {
            dist += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        }
        return dist;
    }
}
