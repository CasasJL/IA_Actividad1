using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class SteeringAgent : MonoBehaviour
{
    public float maxSpeed = 5f;
    public float maxForce = 10f;
    public float avoidanceThreshold = 1f;

    public Animator animator;
    public float walkSpeedFraction = 0.4f;

    private const string VertParam = "Vert";
    private const string StateParam = "State";
    public Vector3 Velocity => velocity;

    private Vector3 velocity;
    private Rigidbody rb;
    private SteeringBehaviour[] behaviours;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        behaviours = GetComponents<SteeringBehaviour>();

        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void FixedUpdate()
    {
        Vector3 totalForce = Vector3.zero;
        Vector3 avoidForce = Vector3.zero;

        foreach (SteeringBehaviour b in behaviours)
        {
            if (!b.enabled) continue;

            if (b is ObstacleAvoidanceSteering) avoidForce += b.GetForce() * b.weight;
            else totalForce += b.GetForce() * b.weight;
        }

        if (avoidForce.magnitude > avoidanceThreshold) totalForce = avoidForce;

        totalForce.y = 0f;
        totalForce = Vector3.ClampMagnitude(totalForce, maxForce);
        velocity = Vector3.ClampMagnitude(velocity + totalForce * Time.fixedDeltaTime, maxSpeed);
        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

        if (velocity != Vector3.zero)
        {
            Vector3 lookDir = new Vector3(velocity.x, 0, velocity.z);
            Quaternion lookRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);
        }

        if (animator != null)
        {
            float s = velocity.magnitude / maxSpeed;
            float vert = Mathf.Clamp01(s / walkSpeedFraction);
            float state = Mathf.InverseLerp(walkSpeedFraction, 1f, s);

            animator.SetFloat(VertParam, vert, 0.1f, Time.fixedDeltaTime);
            animator.SetFloat(StateParam, state, 0.1f, Time.fixedDeltaTime);
        }

        Debug.DrawLine(transform.position, transform.position + velocity, Color.cyan);
        Debug.DrawLine(transform.position, transform.position + totalForce, Color.yellow);
    }
}
