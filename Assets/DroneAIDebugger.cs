using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(DroneController))]
public class DroneAIDebugger : MonoBehaviour
{
    private NavMeshAgent agent;
    private DroneAIManager aiManager;
    private DroneController controller;
    private LineRenderer lineRenderer;

    private bool showReplanFlash = false;
    private float flashDuration = 0.5f;
    private float flashTimer = 0f;

    void Start()
    {
        controller = GetComponent<DroneController>();
        aiManager = GetComponent<DroneAIManager>();
        agent = GetComponent<NavMeshAgent>();

        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.green;
        lineRenderer.endColor = Color.green;
        lineRenderer.positionCount = 0;

        if (aiManager != null)
            aiManager.OnPathReplan += HandlePathReplan;
    }

    void Update()
    {
        DrawPath();

        if (showReplanFlash)
        {
            flashTimer += Time.deltaTime;
            lineRenderer.startColor = Color.Lerp(Color.red, Color.green, flashTimer / flashDuration);
            lineRenderer.endColor = lineRenderer.startColor;
            if (flashTimer >= flashDuration)
                showReplanFlash = false;
        }
    }

    void DrawPath()
    {
        if (agent == null || !agent.hasPath)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        var corners = agent.path.corners;
        lineRenderer.positionCount = corners.Length;
        lineRenderer.SetPositions(corners);
    }

    void HandlePathReplan()
    {
        showReplanFlash = true;
        flashTimer = 0f;
    }

    void OnDrawGizmos()
    {
        if (agent == null || !agent.hasPath)
            return;

        Gizmos.color = Color.yellow;
        var corners = agent.path.corners;
        for (int i = 0; i < corners.Length - 1; i++)
        {
            Gizmos.DrawSphere(corners[i], 0.1f);
            Gizmos.DrawLine(corners[i], corners[i + 1]);
        }
        Gizmos.DrawSphere(corners[corners.Length - 1], 0.15f);
    }
}
