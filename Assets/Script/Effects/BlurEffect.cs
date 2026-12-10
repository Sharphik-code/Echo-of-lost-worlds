using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BlurEffect : MonoBehaviour
{
    [Range(0, 10)] public float blurIntensity = 3f;
    private CanvasRenderer canvasRenderer;

    void Start()
    {
        canvasRenderer = GetComponent<CanvasRenderer>();
        ApplyBlur();
    }

    void Update()
    {
        if (canvasRenderer)
        {
            ApplyBlur();
        }
    }

    private void ApplyBlur()
    {
        // Создаем временную текстуру для размытия
        var sourceTexture = GetComponent<Image>().mainTexture as Texture2D;
        if (sourceTexture == null) return;

        // Применяем размытие через встроенный фильтр
        Texture2D blurredTexture = BlurTexture(sourceTexture, (int)blurIntensity);

        // Создаем спрайт из размытой текстуры
        GetComponent<Image>().sprite = Sprite.Create(
            blurredTexture,
            new Rect(0, 0, blurredTexture.width, blurredTexture.height),
            new Vector2(0.5f, 0.5f)
        );
    }

    private Texture2D BlurTexture(Texture2D source, int radius)
    {
        Texture2D blurred = new Texture2D(source.width, source.height);

        // Простой алгоритм размытия (box blur)
        for (int x = 0; x < source.width; x++)
        {
            for (int y = 0; y < source.height; y++)
            {
                Color sum = Color.clear;
                int count = 0;

                // Собираем цвета соседних пикселей
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        int nx = Mathf.Clamp(x + dx, 0, source.width - 1);
                        int ny = Mathf.Clamp(y + dy, 0, source.height - 1);
                        sum += source.GetPixel(nx, ny);
                        count++;
                    }
                }

                blurred.SetPixel(x, y, sum / count);
            }
        }

        blurred.Apply();
        return blurred;
    }
}