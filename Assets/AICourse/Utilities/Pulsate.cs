using UnityEngine;

public class Pulsate : MonoBehaviour
{
    [Header("Pulsate Settings")]
    [Range(0f, 1f)]
    public float amplitude = 0.2f;

    [Min(0f)]
    public float frequency = 1f;

    public bool initiallyActive = true;

    private Vector3 originalScale;
    private float elapsed;
    private bool isPulsating;

    private void Awake()
    {
        originalScale = transform.localScale;
        isPulsating = initiallyActive;
    }

    private void OnEnable()
    {
        elapsed = 0f;
    }

    private void Update()
    {
        if (!isPulsating) return;

        elapsed += Time.deltaTime;

        float factor = 1f + amplitude *
            Mathf.Sin(2f * Mathf.PI * frequency * elapsed);

        transform.localScale = originalScale * factor;
    }

    public void StartPulsate()
    {
        elapsed = 0f;
        isPulsating = true;
    }

    public void StopPulsate()
    {
        isPulsating = false;
        transform.localScale = originalScale;
    }

    private void OnDisable()
    {
        transform.localScale = originalScale;
    }
}