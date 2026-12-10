using UnityEngine;
using System.Collections;

public class WorldGenerator : MonoBehaviour
{
    [Header("World Settings")]
    public int worldWidth = 100;
    public int worldHeight = 50;
    public int minSurfaceHeight = 10;
    public int maxSurfaceHeight = 20;

    [Header("Terrain Settings")]
    public float terrainRoughness = 0.05f;
    public float terrainDetail = 0.1f;
    public float terrainSmoothness = 2f;

    [Header("Flower Settings")]
    public float flowerZoneMinHeight = 0.7f; // Относительная высота для цветов (0-1)
    public float flowerSpawnChance = 0.15f;
    public GameObject[] flowerPrefabs;

    [Header("Block Prefabs")]
    public GameObject dirtBlockPrefab;
    public GameObject grassBlockPrefab;
    public GameObject stoneBlockPrefab;

    private int[] surfaceLevels;

    private void Start()
    {
        GenerateWorld();
    }

    private void GenerateWorld()
    {
        surfaceLevels = new int[worldWidth];

        // 1. Генерация уровней поверхности с холмами и впадинами
        GenerateSurfaceLevels();

        // 2. Генерация блоков мира
        GenerateTerrain();

        // 3. Генерация декораций (цветы)
        GenerateDecorations();
    }

    private void GenerateSurfaceLevels()
    {
        // Начальная точка
        float baseHeight = Random.Range(minSurfaceHeight, maxSurfaceHeight);
        surfaceLevels[0] = (int)baseHeight;

        // Генерация плавных холмов и впадин
        for (int x = 1; x < worldWidth; x++)
        {
            // Основной шум для общей формы
            float perlin = Mathf.PerlinNoise(x * terrainRoughness, 0) * 10f;

            // Детализированный шум для неровностей
            float detailNoise = Mathf.PerlinNoise(x * terrainDetail, 100) * terrainSmoothness;

            // Комбинируем и ограничиваем высоту
            float newHeight = surfaceLevels[x - 1] + (perlin + detailNoise - terrainSmoothness);
            newHeight = Mathf.Clamp(newHeight, minSurfaceHeight, maxSurfaceHeight);

            surfaceLevels[x] = (int)newHeight;
        }

        // Сглаживание резких перепадов
        SmoothTerrain(3);
    }

    private void SmoothTerrain(int iterations)
    {
        for (int i = 0; i < iterations; i++)
        {
            for (int x = 1; x < worldWidth - 1; x++)
            {
                surfaceLevels[x] = (surfaceLevels[x - 1] + surfaceLevels[x] + surfaceLevels[x + 1]) / 3;
            }
        }
    }

    private void GenerateTerrain()
    {
        for (int x = 0; x < worldWidth; x++)
        {
            int surfaceY = surfaceLevels[x];

            // Генерация дерна на поверхности
            Instantiate(grassBlockPrefab, new Vector2(x, surfaceY), Quaternion.identity);

            // Генерация земли под дерном (3-5 блоков)
            int dirtDepth = Random.Range(3, 6);
            for (int y = surfaceY - 1; y > surfaceY - dirtDepth; y--)
            {
                Instantiate(dirtBlockPrefab, new Vector2(x, y), Quaternion.identity);
            }

            // Генерация камня ниже слоя земли
            for (int y = surfaceY - dirtDepth; y >= 0; y--)
            {
                Instantiate(stoneBlockPrefab, new Vector2(x, y), Quaternion.identity);
            }
        }
    }

    private void GenerateDecorations()
    {
        // Находим минимальную и максимальную высоту поверхности
        int minSurface = Mathf.Min(surfaceLevels);
        int maxSurface = Mathf.Max(surfaceLevels);
        int heightRange = maxSurface - minSurface;

        for (int x = 0; x < worldWidth; x++)
        {
            float relativeHeight = (float)(surfaceLevels[x] - minSurface) / heightRange;

            // Цветы появляются только на достаточно высоких участках
            if (relativeHeight > flowerZoneMinHeight && Random.value < flowerSpawnChance)
            {
                // Выбираем случайный цветок
                int flowerIndex = Random.Range(0, flowerPrefabs.Length);
                Instantiate(
                    flowerPrefabs[flowerIndex],
                    new Vector2(x, surfaceLevels[x] + 1),
                    Quaternion.identity
                );
            }
        }
    }
}