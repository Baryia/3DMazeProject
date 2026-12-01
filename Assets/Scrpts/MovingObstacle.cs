using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Endpoints (Keep Outside This Hierarchy)")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool enabledMovement = true;

    private bool movingToB = true;

    private void OnValidate()
    {
        if (moveSpeed < 0f)
        {
            moveSpeed = 0f;
        }
    }

    private void Update()
    {
        if (!enabledMovement || pointA == null || pointB == null)
        {
            return;
        }

        Transform target = movingToB ? pointB : pointA;
        float speed = Mathf.Max(0f, moveSpeed);

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) <= 0.001f)
        {
            transform.position = target.position;
            movingToB = !movingToB;
        }
    }
}