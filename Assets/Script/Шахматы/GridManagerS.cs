using UnityEngine;

public class GridManagerS : MonoBehaviour
{
    public static GridManagerS Instance { get; private set; }

    [Header("Grid Settings")]
    public float cellSize = 1f;
    public int gridWidth = 8;
    public int gridHeight = 8;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public Vector2 GetWorldPosition(int x, int y)
    {
        return new Vector2(x * cellSize, y * cellSize);
    }

    public Vector2Int GetGridPosition(Vector2 worldPosition)
    {
        int x = Mathf.RoundToInt(worldPosition.x / cellSize);
        int y = Mathf.RoundToInt(worldPosition.y / cellSize);
        return new Vector2Int(x, y);
    }
}