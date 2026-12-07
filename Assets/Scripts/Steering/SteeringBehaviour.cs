using UnityEngine;


[RequireComponent(typeof(SteeringAgent))]
public abstract class SteeringBehaviour : MonoBehaviour
{
    public float weight = 1f;

    public bool IsActive { get; protected set; }

    protected SteeringAgent agent;

    protected virtual void Awake()
    {
        agent = GetComponent<SteeringAgent>();
    }

    public abstract Vector3 GetForce();

    protected static void DrawCircle(Vector3 center, float radius, int segments = 48)
    {
        center.y += 0.05f;
        Vector3 prev = center + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            Vector3 next = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
