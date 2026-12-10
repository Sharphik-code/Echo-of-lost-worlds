using UnityEngine;

public class GradientBackground : MonoBehaviour
{
    [Header("Settings")]
    public Camera targetCamera;
    [Range(0.1f, 5f)] public float colorChangeSpeed = 1f;
    [Range(0f, 0.2f)] public float hueRange = 0.1f; // Диапазон оттенков (0-красный, 0.1-оранжевый)
    [Range(0.7f, 1f)] public float minBrightness = 0.8f; // Минимальная яркость (чтобы не было слишком светло)
    [Range(0.7f, 1f)] public float maxBrightness = 1f; // Максимальная яркость

    [Header("Advanced")]
    public bool pingPong = true; // Плавное движение туда-обратно
    [Range(0f, 1f)] public float saturation = 0.9f; // Насыщенность цвета

    private float hue = 0f;
    private int direction = 1;

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    void Update()
    {
        UpdateHue();
        UpdateBackgroundColor();
    }

    void UpdateHue()
    {
        if (pingPong)
        {
            // Плавное движение вперед-назад
            hue += colorChangeSpeed * Time.deltaTime * direction;

            if (hue >= hueRange || hue <= 0f)
                direction *= -1;
        }
        else
        {
            // Циклическое изменение
            hue += colorChangeSpeed * Time.deltaTime;
            if (hue > hueRange) hue = 0f;
            if (hue < 0f) hue = hueRange;
        }
    }

    void UpdateBackgroundColor()
    {
        // Рассчитываем яркость (пульсация между min и max)
        float brightness = Mathf.Lerp(minBrightness, maxBrightness,
                                    Mathf.PingPong(Time.time * colorChangeSpeed * 0.5f, 1f));

        // Создаем цвет в HSV и конвертируем в RGB
        Color newColor = Color.HSVToRGB(hue, saturation, brightness);

        // Применяем к камере
        targetCamera.backgroundColor = newColor;
    }

    // Для удобства в редакторе - превью цвета
    void OnValidate()
    {
        if (targetCamera != null && !Application.isPlaying)
        {
            UpdateBackgroundColor();
        }
    }
}