using UnityEngine;

public class ObstacleAvoidanceSteering : SteeringBehaviour
{
    public float lookAhead = 3f;
    public float sideAngle = 30f;
    public LayerMask obstacleMask;

    public override Vector3 GetForce()
    {
        Vector3 forward = agent.Velocity.sqrMagnitude > 0.01f ? agent.Velocity.normalized : transform.forward;

        float front = CastRay(forward);
        float left = CastRay(Quaternion.Euler(0f, -sideAngle, 0f) * forward);
        float right = CastRay(Quaternion.Euler(0f, sideAngle, 0f) * forward);

        float closest = Mathf.Min(front, left, right);
        IsActive = closest < lookAhead;
        if (!IsActive) return Vector3.zero;

        float side = right > left ? 1f : -1f;
        Vector3 turn = Vector3.Cross(Vector3.up, forward) * side;
        float urgency = 1f - closest / lookAhead;

        return (turn - forward * 0.5f).normalized * agent.maxForce * urgency;
    }

    float CastRay(Vector3 dir)
    {
        Vector3 origin = transform.position + Vector3.up * 0.3f;
        bool hit = Physics.Raycast(origin, dir, out RaycastHit info, lookAhead, obstacleMask, QueryTriggerInteraction.Ignore);
        float distance = hit ? info.distance : lookAhead;
        Debug.DrawRay(origin, dir * distance, hit ? Color.red : Color.gray);
        return distance;
    }
}
