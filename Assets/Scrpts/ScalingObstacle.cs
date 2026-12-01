using UnityEngine;

public class ScalingObstacle : MonoBehaviour
{
    [Header("Scale Settings")]
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 5f;
    [SerializeField] private float scaleSpeed = 1.5f;
    [SerializeField] private bool animationEnabled = true;

    private bool isGrowing = true;
    private float currentScale;

    private void Awake()
    {
        SanitizeSettings();
        currentScale = Mathf.Clamp(transform.localScale.x, minScale, maxScale);
        ApplyScale(currentScale);
    }

    private void OnValidate()
    {
        SanitizeSettings();
    }

    private void Update()
    {
        if (!animationEnabled)
        {
            return;
        }

        float step = Mathf.Max(0f, scaleSpeed) * Time.deltaTime;

        if (isGrowing)
        {
            currentScale += step;
            if (currentScale >= maxScale)
            {
                currentScale = maxScale;
                isGrowing = false;
            }
        }
        else
        {
            currentScale -= step;
            if (currentScale <= minScale)
            {
                currentScale = minScale;
                isGrowing = true;
            }
        }

        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);
        ApplyScale(currentScale);
    }

    private void ApplyScale(float uniformScale)
    {
        transform.localScale = new Vector3(uniformScale, uniformScale, uniformScale);
    }

    private void SanitizeSettings()
    {
        if (minScale <= 0f)
        {
            minScale = 0.1f;
        }

        if (maxScale <= minScale)
        {
            maxScale = minScale + 1f;
        }

        if (scaleSpeed < 0f)
        {
            scaleSpeed = 0f;
        }
    }
}