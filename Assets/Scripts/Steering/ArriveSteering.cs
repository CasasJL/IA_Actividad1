using UnityEngine;

public class ArriveSteering : SteeringBehaviour
{
    public Transform target;
    public float slowingRadius = 3f;

    public override Vector3 GetForce()
    {
        IsActive = false;
        if (target == null) return Vector3.zero;
        IsActive = true;

        Vector3 toTarget = target.position - transform.position;
        // Tema 5: la distancia incluía la altura. Se añade esta línea para medir solo sobre el suelo.
        toTarget.y = 0f;
        float distance = toTarget.magnitude;

        float speed = agent.maxSpeed;
        if (distance < slowingRadius)
        {
            speed = agent.maxSpeed * (distance / slowingRadius);
        }

        Vector3 desired = toTarget.normalized * speed;
        // Tema 5: el propio script aplicaba la fuerza y movía al agente.
        // Se quitó para devolver solo la fuerza y que el SteeringAgent la combine con las demás.
        // Vector3 steering = Vector3.ClampMagnitude(desired - velocity, maxForce);
        // velocity = Vector3.ClampMagnitude(velocity + steering * Time.deltaTime, maxSpeed);
        // transform.position += velocity * Time.deltaTime;
        // if (velocity != Vector3.zero) transform.forward = velocity.normalized;
        return desired - agent.Velocity;
    }

    void OnDrawGizmos()
    {
        if (target == null) return;

        Gizmos.color = Color.blue;
        DrawCircle(target.position, slowingRadius);
        Gizmos.DrawLine(transform.position, target.position);
    }
}
