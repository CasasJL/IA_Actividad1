using UnityEngine;

public class PursuitSteering : SteeringBehaviour
{
    public SteeringAgent target;

    public float detectionRadius = 12f;

    private Vector3 futurePosition;

    public override Vector3 GetForce()
    {
        IsActive = false;
        if (target == null) return Vector3.zero;

        Vector3 toTarget = target.transform.position - transform.position;
        float distance = toTarget.magnitude;
        if (distance > detectionRadius) return Vector3.zero;
        IsActive = true;

        float speed = agent.Velocity.magnitude;
        float prediction = (speed <= distance / 2f) ? 1f : distance / speed;


        futurePosition = target.transform.position + target.Velocity * prediction;
        Vector3 desired = (futurePosition - transform.position).normalized * agent.maxSpeed;

        return desired - agent.Velocity;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = IsActive ? new Color(1f, 0.5f, 0f) : new Color(1f, 0.5f, 0f, 0.3f);
        DrawCircle(transform.position, detectionRadius);

        if (Application.isPlaying && IsActive)
        {
            Gizmos.DrawLine(transform.position, futurePosition);
            Gizmos.DrawWireSphere(futurePosition, 0.3f);
        }
    }
}
