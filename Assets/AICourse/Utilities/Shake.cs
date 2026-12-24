using UnityEngine;

public class Shake : MonoBehaviour
{
    [Header("Shake Settings")]
    public float amplitude = 0.05f;
    public float frequency = 20f;

    private Vector3 originalPosition;
    private bool isShaking = false;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        if (!isShaking) return;

        float x = (Mathf.PerlinNoise(Time.time * frequency, 0f) * 2f - 1f) * amplitude;
        float y = (Mathf.PerlinNoise(0f, Time.time * frequency) * 2f - 1f) * amplitude;

        transform.localPosition = originalPosition + new Vector3(x, y, 0f);
    }

    public void StartShake()
    {
        originalPosition = transform.localPosition;
        isShaking = true;
    }

    public void StopShake()
    {
        isShaking = false;
        transform.localPosition = originalPosition;
    }

    void OnDisable()
    {
        StopShake();
    }
}