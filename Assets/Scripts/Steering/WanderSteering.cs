using UnityEngine;


public class WanderSteering : SteeringBehaviour
{
    public float wanderRadius = 2f;
    public float wanderDistance = 4f;
    public float wanderJitter = 0.2f;


    [Range(0f, 1f)] public float speedFactor = 0.4f;

    public SteeringBehaviour[] pauseWhileActive;

    private Vector3 wanderTarget;
    private Vector3 worldTarget;

    void Start()
    {
        wanderTarget = Random.insideUnitSphere * wanderRadius;
        wanderTarget.y = 0f;
    }

    public override Vector3 GetForce()
    {
        IsActive = false;

        foreach (SteeringBehaviour b in pauseWhileActive)
            if (b != null && b.enabled && b.IsActive) return Vector3.zero;

        IsActive = true;

        wanderTarget += new Vector3(Random.Range(-1f, 1f) * wanderJitter, 0, Random.Range(-1f, 1f) * wanderJitter);
        wanderTarget = wanderTarget.normalized * wanderRadius;
        Vector3 localTarget = wanderTarget + Vector3.forward * wanderDistance;
        worldTarget = transform.TransformPoint(localTarget);

        Vector3 desired = (worldTarget - transform.position).normalized * agent.maxSpeed * speedFactor;
        return desired - agent.Velocity;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || !IsActive) return;

        Gizmos.color = Color.green;
        DrawCircle(transform.TransformPoint(Vector3.forward * wanderDistance), wanderRadius, 24);
        Gizmos.DrawWireSphere(worldTarget, 0.15f);
    }
}
