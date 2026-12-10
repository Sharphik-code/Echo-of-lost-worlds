using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(RawImage))]
public class RadarChartController : MonoBehaviour
{
    [Header("Ссылки")]
    public PlayerStats playerStats;

    [Header("Настройки диаграммы")]
    public int textureSize = 256;
    public float radius = 100f;
    public bool autoAdjustRadius = true;
    public float radiusFactor = 0.4f;
    public Color fillColor = new Color(0, 1, 0, 0.5f);
    public Color lineColor = Color.green;
    public bool drawOutline = true;
    public bool drawFill = true;

    [Header("Оси")]
    public bool drawAxes = true;
    public Color axesColor = Color.gray;
    public bool drawMaxRadiusCircle = false;

    [Header("Толщина линий")]
    public int axisThickness = 2;
    public int outlineThickness = 1;

    [Header("Отметки уровней")]
    public bool drawLevelMarks = true;
    public Color marksColor = Color.white;
    public float markLength = 5f;
    public float bigMarkRadius = 8f;
    public bool fillBigMarks = true;

    [Header("Анимация вершин")]
    public bool animateVertices = true;
    public float animationAmplitude = 0.05f;
    public float animationSpeed = 2f;

    [Header("Обновление")]
    public bool updatePeriodically = true;
    public float updateInterval = 0.1f; // обновление каждые 0.1 секунды

    private RawImage rawImage;
    private Texture2D texture;
    private float[] statValues = new float[4];
    private bool needRedraw = true;
    private bool isAnimating = false;
    private float animationTime = 0f;
    private float lastUpdateTime = 0f;

    void Awake()
    {
        rawImage = GetComponent<RawImage>();
        texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        rawImage.texture = texture;
    }

    void Start()
    {
        if (autoAdjustRadius)
            radius = textureSize * radiusFactor;

        // Принудительно обновляем значения в Start
        RefreshStatsFromPlayer();
        
        // Если нет PlayerStats, используем тестовые значения
        if (playerStats == null)
        {
            Debug.LogWarning("PlayerStats не назначен, используются тестовые значения");
            statValues = new float[] { 0.8f, 0.5f, 0.3f, 0.6f };
        }

        // Проверка на нулевые значения
        bool allZero = true;
        for (int i = 0; i < 4; i++)
            if (statValues[i] > 0.01f) { allZero = false; break; }
        if (allZero)
            statValues = new float[] { 0.8f, 0.5f, 0.3f, 0.6f };

        needRedraw = true;
        RedrawTexture();
    }

    void OnEnable()
    {
        // При повторной активации объекта - обновляем данные
        RefreshStatsFromPlayer();
        needRedraw = true;
    }

    void Update()
    {
        // Периодическое обновление из PlayerStats
        if (updatePeriodically && playerStats != null)
        {
            if (Time.time - lastUpdateTime >= updateInterval)
            {
                RefreshStatsFromPlayer();
                lastUpdateTime = Time.time;
            }
        }

        if (isAnimating)
        {
            animationTime += Time.deltaTime * animationSpeed;
            needRedraw = true;
        }

        if (needRedraw)
        {
            RedrawTexture();
            needRedraw = false;
        }

        // Тест по P (оставлен для отладки)
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Тестовые случайные значения");
            statValues[0] = UnityEngine.Random.Range(0.2f, 1f);
            statValues[1] = UnityEngine.Random.Range(0.2f, 1f);
            statValues[2] = UnityEngine.Random.Range(0.2f, 1f);
            statValues[3] = UnityEngine.Random.Range(0.2f, 1f);
            needRedraw = true;
        }
    }

    // Новый метод для принудительного обновления значений из PlayerStats
    public void RefreshStatsFromPlayer()
    {
        if (playerStats == null) return;
        
        float old0 = statValues[0];
        statValues[0] = playerStats.regenerationLevel / 5f;
        statValues[1] = playerStats.strengthLevel / 5f;
        statValues[2] = playerStats.agilityLevel / 5f;
        statValues[3] = playerStats.enduranceLevel / 5f;
        
        // Проверка, изменились ли значения
        if (Math.Abs(old0 - statValues[0]) > 0.01f || needRedraw == false)
        {
            needRedraw = true;
        }
    }

    public void SetAnimate(bool animate)
    {
        isAnimating = animate && animateVertices;
        if (!isAnimating)
            needRedraw = true;
    }

    // Публичный метод для принудительного обновления извне
    public void ForceUpdate()
    {
        RefreshStatsFromPlayer();
        needRedraw = true;
    }

    void UpdateChart()
    {
        RefreshStatsFromPlayer();
    }

    void RedrawTexture()
    {
        // Перед отрисовкой ещё раз убеждаемся, что значения актуальны
        if (playerStats != null)
        {
            RefreshStatsFromPlayer();
        }

        Color[] clearPixels = new Color[textureSize * textureSize];
        for (int i = 0; i < clearPixels.Length; i++) clearPixels[i] = Color.clear;
        texture.SetPixels(clearPixels);

        Vector2 center = new Vector2(textureSize / 2f, textureSize / 2f);
        float[] angles = { 90f, 0f, 270f, 180f };

        // радиусы вершин с учётом анимации
        float[] animatedRadii = new float[4];
        for (int i = 0; i < 4; i++)
        {
            float baseR = radius * statValues[i];
            if (isAnimating)
            {
                float phase = i * Mathf.PI / 2f;
                float offset = Mathf.Sin(animationTime + phase) * (radius * animationAmplitude);
                animatedRadii[i] = Mathf.Max(0, baseR + offset);
            }
            else
            {
                animatedRadii[i] = baseR;
            }
        }

        // вершины диаграммы и макс. вершины (для осей)
        Vector2[] vertices = new Vector2[4];
        Vector2[] maxVertices = new Vector2[4];
        for (int i = 0; i < 4; i++)
        {
            float angle = angles[i] * Mathf.Deg2Rad;
            vertices[i] = center + new Vector2(Mathf.Cos(angle) * animatedRadii[i], Mathf.Sin(angle) * animatedRadii[i]);
            maxVertices[i] = center + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }

        // оси
        if (drawAxes)
        {
            for (int i = 0; i < 4; i++)
                DrawThickLine(center, maxVertices[i], axesColor, axisThickness);
            if (drawMaxRadiusCircle)
                DrawThickCircle(center, radius, axesColor, axisThickness);
        }

        // отметки уровней
        if (drawLevelMarks)
            DrawLevelMarks(center, angles, radius);

        // заливка диаграммы
        if (drawFill)
        {
            for (int y = 0; y < textureSize; y++)
                for (int x = 0; x < textureSize; x++)
                    if (PointInPolygon(new Vector2(x, y), vertices))
                        texture.SetPixel(x, y, fillColor);
        }

        // контур диаграммы
        if (drawOutline)
        {
            DrawThickLine(vertices[0], vertices[1], lineColor, outlineThickness);
            DrawThickLine(vertices[1], vertices[2], lineColor, outlineThickness);
            DrawThickLine(vertices[2], vertices[3], lineColor, outlineThickness);
            DrawThickLine(vertices[3], vertices[0], lineColor, outlineThickness);
        }

        texture.Apply();
    }

    // ... остальные методы (DrawLevelMarks, DrawFilledCircle, DrawThickLine и т.д.) остаются без изменений ...
    // (скопируйте их из вашего оригинального кода)

    private void DrawLevelMarks(Vector2 center, float[] anglesDeg, float maxRadius)
    {
        for (int level = 1; level <= 5; level++)
        {
            float t = level / 5f;
            float dist = maxRadius * t;

            for (int axis = 0; axis < 4; axis++)
            {
                float angle = anglesDeg[axis] * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 point = center + dir * dist;

                if (level == 5)
                {
                    if (fillBigMarks)
                        DrawFilledCircle(point, bigMarkRadius, marksColor);
                    else
                        DrawThickCircle(point, bigMarkRadius, marksColor, 1);
                }
                else
                {
                    Vector2 perp = new Vector2(-dir.y, dir.x);
                    Vector2 p1 = point - perp * (markLength * 0.5f);
                    Vector2 p2 = point + perp * (markLength * 0.5f);
                    DrawLine(p1, p2, marksColor);
                }
            }
        }
    }

    private void DrawFilledCircle(Vector2 center, float r, Color color)
    {
        int x0 = Mathf.RoundToInt(center.x - r);
        int x1 = Mathf.RoundToInt(center.x + r);
        int y0 = Mathf.RoundToInt(center.y - r);
        int y1 = Mathf.RoundToInt(center.y + r);

        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                if (x >= 0 && x < textureSize && y >= 0 && y < textureSize)
                {
                    float dx = x - center.x;
                    float dy = y - center.y;
                    if (dx * dx + dy * dy <= r * r)
                        texture.SetPixel(x, y, color);
                }
            }
        }
    }

    private void DrawThickLine(Vector2 p1, Vector2 p2, Color color, int thickness)
    {
        if (thickness <= 1)
        {
            DrawLine(p1, p2, color);
            return;
        }
        Vector2 dir = (p2 - p1).normalized;
        Vector2 perp = new Vector2(-dir.y, dir.x);
        int half = thickness / 2;
        for (int i = -half; i <= half; i++)
        {
            Vector2 offset = perp * i;
            DrawLine(p1 + offset, p2 + offset, color);
        }
    }

    private void DrawThickCircle(Vector2 center, float r, Color color, int thickness)
    {
        if (thickness <= 1)
        {
            DrawCircle(center, r, color);
            return;
        }
        for (int i = 0; i < thickness; i++)
        {
            float offset = i - (thickness - 1) / 2f;
            DrawCircle(center, r + offset, color);
        }
    }

    private bool PointInPolygon(Vector2 point, Vector2[] polygon)
    {
        int j = polygon.Length - 1;
        bool inside = false;
        for (int i = 0; i < polygon.Length; i++)
        {
            if (((polygon[i].y > point.y) != (polygon[j].y > point.y)) &&
                (point.x < (polygon[j].x - polygon[i].x) * (point.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x))
                inside = !inside;
            j = i;
        }
        return inside;
    }

    private void DrawLine(Vector2 p1, Vector2 p2, Color color)
    {
        int x0 = Mathf.RoundToInt(p1.x);
        int y0 = Mathf.RoundToInt(p1.y);
        int x1 = Mathf.RoundToInt(p2.x);
        int y1 = Mathf.RoundToInt(p2.y);

        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            if (x0 >= 0 && x0 < textureSize && y0 >= 0 && y0 < textureSize)
                texture.SetPixel(x0, y0, color);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx) { err += dx; y0 += sy; }
        }
    }

    private void DrawCircle(Vector2 center, float r, Color color)
    {
        int steps = 360;
        float angleStep = 2 * Mathf.PI / steps;
        Vector2 prev = center + new Vector2(r, 0);
        for (int i = 1; i <= steps; i++)
        {
            float angle = i * angleStep;
            Vector2 next = center + new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            DrawLine(prev, next, color);
            prev = next;
        }
    }

    void OnDestroy()
    {
        if (playerStats != null)
            playerStats.OnStatsChanged -= UpdateChart;
    }
}