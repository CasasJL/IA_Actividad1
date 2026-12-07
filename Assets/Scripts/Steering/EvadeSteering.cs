using UnityEngine;


public class EvadeSteering : SteeringBehaviour
{
    public SteeringAgent threat;
    public float evadeRadius = 10f;

    private Vector3 futurePosition;
    private int lastSide = 1;

    public override Vector3 GetForce()
    {
        IsActive = false;
        if (threat == null) return Vector3.zero;

        Vector3 toThreat = threat.transform.position - transform.position;
        if (toThreat.magnitude >= evadeRadius) return Vector3.zero;
        IsActive = true;

        float prediction = toThreat.magnitude / Mathf.Max(agent.Velocity.magnitude + threat.Velocity.magnitude, 0.01f);
        futurePosition = threat.transform.position + threat.Velocity * prediction;

        Vector3 fleeDir = (transform.position - futurePosition).normalized;
        if (Vector3.Dot(fleeDir, agent.Velocity) < 0f)
        {
            Vector3 side = Vector3.Cross(Vector3.up, fleeDir);
            float d = Vector3.Dot(side, agent.Velocity);
            if (d != 0f) lastSide = d > 0f ? 1 : -1;
            fleeDir = side * lastSide;
        }
        Vector3 desired = fleeDir * agent.maxSpeed;
        return desired - agent.Velocity;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = IsActive ? Color.red : new Color(1f, 0f, 0f, 0.3f);
        DrawCircle(transform.position, evadeRadius);

        if (Application.isPlaying && IsActive)
            Gizmos.DrawWireSphere(futurePosition, 0.3f);
    }
}
