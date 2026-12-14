using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PulsatingGlow : MonoBehaviour
{
    [Header("Glow")]
    [ColorUsage(true, true)]
    public Color glowColor = Color.red;

    [Range(0f, 20f)]
    public float glowRadius = 5f;

    [Range(0.1f, 5f)]
    public float glowSoftness = 2f;

    [Header("Intensity")]
    [Min(0f)]
    public float minIntensity = 0.5f;

    [Min(0f)]
    public float maxIntensity = 5f;

    [Header("Pulsation")]
    [Min(0f)]
    public float frequency = 1f;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private MaterialPropertyBlock originalBlock;

    private float elapsed;
    private bool initialized;

    private static readonly int GlowColorID =
        Shader.PropertyToID("_GlowColor");

    private static readonly int GlowRadiusID =
        Shader.PropertyToID("_GlowRadius");

    private static readonly int GlowSoftnessID =
        Shader.PropertyToID("_GlowSoftness");

    private static readonly int GlowIntensityID =
        Shader.PropertyToID("_GlowIntensity");

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (initialized)
            return;

        spriteRenderer = GetComponent<SpriteRenderer>();

        propertyBlock = new MaterialPropertyBlock();
        originalBlock = new MaterialPropertyBlock();

        initialized = true;
    }

    private void OnEnable()
    {
        Initialize();

        // Preserve the original property overrides
        spriteRenderer.GetPropertyBlock(originalBlock);

        elapsed = 0f;

        UpdateGlow();
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        UpdateGlow();
    }

    private void UpdateGlow()
    {
        if (spriteRenderer == null)
            return;

        float t = (
            Mathf.Sin(
                2f * Mathf.PI * frequency * elapsed
            ) + 1f
        ) * 0.5f;

        float intensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            t
        );

        spriteRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor(
            GlowColorID,
            glowColor
        );

        propertyBlock.SetFloat(
            GlowRadiusID,
            glowRadius
        );

        propertyBlock.SetFloat(
            GlowSoftnessID,
            glowSoftness
        );

        propertyBlock.SetFloat(
            GlowIntensityID,
            intensity
        );

        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        if (!initialized || spriteRenderer == null)
            return;

        // Restore the original property overrides
        spriteRenderer.SetPropertyBlock(originalBlock);
    }
}