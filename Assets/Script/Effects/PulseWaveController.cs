using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PulseWaveController : MonoBehaviour
{
    [Header("Параметры пульсации")]
    public float waveSpeed = 2f;
    public float waveFrequency = 5f;
    [Range(0f, 1f)]
    public float waveAmplitude = 0.3f;
    public Color waveColor = Color.white;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        // Получаем текущий MaterialPropertyBlock или создаём новый
        spriteRenderer.GetPropertyBlock(propertyBlock);

        // Устанавливаем параметры шейдера
        propertyBlock.SetFloat("_WaveSpeed", waveSpeed);
        propertyBlock.SetFloat("_WaveFrequency", waveFrequency);
        propertyBlock.SetFloat("_WaveAmplitude", waveAmplitude);
        propertyBlock.SetColor("_WaveColor", waveColor);

        // Применяем обратно
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }
}