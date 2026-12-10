using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Настройки сетки")]
    public float cellSize = 10f;
    public int gridWidth = 50; // Количество клеток по ширине
    public int gridHeight = 50; // Количество клеток по высоте
    public Color gridColor = new Color(1f, 1f, 1f, 0.3f);

    [Header("Компоненты")]
    public Material gridMaterial;

    private LineRenderer[] verticalLines;
    private LineRenderer[] horizontalLines;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        // Рассчитываем границы сетки
        float halfWidth = (gridWidth * cellSize) / 2f;
        float halfHeight = (gridHeight * cellSize) / 2f;

        // Создаем вертикальные линии
        verticalLines = new LineRenderer[gridWidth + 1];
        for (int x = 0; x <= gridWidth; x++)
        {
            GameObject lineObj = new GameObject($"VerticalLine_{x}");
            lineObj.transform.parent = transform;

            LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.material = gridMaterial;
            lineRenderer.startColor = gridColor;
            lineRenderer.endColor = gridColor;

            // Позиция линии
            float xPos = -halfWidth + (x * cellSize);

            // Устанавливаем точки линии
            lineRenderer.SetPosition(0, new Vector3(xPos, 0.01f, -halfHeight));
            lineRenderer.SetPosition(1, new Vector3(xPos, 0.01f, halfHeight));

            verticalLines[x] = lineRenderer;
        }

        // Создаем горизонтальные линии
        horizontalLines = new LineRenderer[gridHeight + 1];
        for (int z = 0; z <= gridHeight; z++)
        {
            GameObject lineObj = new GameObject($"HorizontalLine_{z}");
            lineObj.transform.parent = transform;

            LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.material = gridMaterial;
            lineRenderer.startColor = gridColor;
            lineRenderer.endColor = gridColor;

            // Позиция линии
            float zPos = -halfHeight + (z * cellSize);

            // Устанавливаем точки линии
            lineRenderer.SetPosition(0, new Vector3(-halfWidth, 0.01f, zPos));
            lineRenderer.SetPosition(1, new Vector3(halfWidth, 0.01f, zPos));

            horizontalLines[z] = lineRenderer;
        }
    }

    void OnDestroy()
    {
        // Очистка при уничтожении
        if (verticalLines != null)
        {
            foreach (var line in verticalLines)
            {
                if (line != null && line.gameObject != null)
                    Destroy(line.gameObject);
            }
        }

        if (horizontalLines != null)
        {
            foreach (var line in horizontalLines)
            {
                if (line != null && line.gameObject != null)
                    Destroy(line.gameObject);
            }
        }
    }
}