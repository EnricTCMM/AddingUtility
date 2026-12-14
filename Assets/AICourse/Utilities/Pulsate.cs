using UnityEngine;

public class Pulsate : MonoBehaviour
{
    [Range(0f, 1f)]
    public float amplitude = 0.2f;

    [Min(0f)]
    public float frequency = 1f;

    private Vector3 originalScale;
    private float elapsed;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        elapsed = 0f;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        float factor = 1f + amplitude *
            Mathf.Sin(2f * Mathf.PI * frequency * elapsed);

        transform.localScale = originalScale * factor;
    }

    private void OnDisable()
    {
        transform.localScale = originalScale;
    }
}