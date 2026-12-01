using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private bool enabledRotation = true;

    private void OnValidate()
    {
        if (rotationSpeed < 0f)
        {
            rotationSpeed = 0f;
        }

        if (rotationAxis.sqrMagnitude < 0.0001f)
        {
            rotationAxis = Vector3.up;
        }
    }

    private void Update()
    {
        if (!enabledRotation)
        {
            return;
        }

        Vector3 axis = rotationAxis.sqrMagnitude < 0.0001f
            ? Vector3.up
            : rotationAxis.normalized;

        float speed = Mathf.Max(0f, rotationSpeed);
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}