using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    [Header("Arrow Settings")]
    public GameObject arrowPrefab; // Префаб стрелы
    public float arrowSpeed = 5f; // Скорость стрелы
    
    [Header("Spawn Settings")]
    public int arrowsPerSpawn = 1; // Количество стрел за раз (1, 2 или 3)
    public float spawnCooldown = 2f; // Кулдаун между спавнами
    
    [Header("Spawn Positions")]
    public Transform[] spawnPositions; // Массив позиций спавна (3 позиции)

    private float lastSpawnTime;
    private Transform player;

    void Start()
    {
        // Ищем игрока по тегу
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure your player has tag 'Player'");
        }

        // Проверяем настройки
        if (arrowPrefab == null)
            Debug.LogError("Arrow Prefab is not assigned!");
        
        if (spawnPositions == null || spawnPositions.Length == 0)
            Debug.LogError("Spawn Positions are not assigned!");

        lastSpawnTime = Time.time;
    }

    void Update()
    {
        if (player == null) return;

        if (Time.time - lastSpawnTime >= spawnCooldown)
        {
            SpawnArrows();
            lastSpawnTime = Time.time;
        }
    }

    void SpawnArrows()
    {
        if (arrowPrefab == null || spawnPositions.Length == 0) return;

        Debug.Log($"Spawning {arrowsPerSpawn} arrows");

        // Создаем список доступных позиций
        List<int> availablePositions = new List<int> { 0, 1, 2 };
        
        // Выбираем случайные позиции в зависимости от количества стрел
        for (int i = 0; i < arrowsPerSpawn && availablePositions.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availablePositions.Count);
            int spawnIndex = availablePositions[randomIndex];
            availablePositions.RemoveAt(randomIndex);
            
            SpawnArrowAtPosition(spawnIndex);
        }
    }

    void SpawnArrowAtPosition(int positionIndex)
    {
        if (positionIndex < 0 || positionIndex >= spawnPositions.Length || spawnPositions[positionIndex] == null)
        {
            Debug.LogError("Invalid spawn position!");
            return;
        }

        GameObject arrow = Instantiate(arrowPrefab, spawnPositions[positionIndex].position, Quaternion.identity);
        Debug.Log($"Arrow spawned at position {positionIndex}");

        // Направление к игроку (справа налево)
        Vector3 direction = (player.position - spawnPositions[positionIndex].position).normalized;
        
        // Устанавливаем скорость стрелы
        ArrowController arrowController = arrow.GetComponent<ArrowController>();
        if (arrowController != null)
        {
            arrowController.SetDirection(direction);
            arrowController.speed = arrowSpeed;
        }
        else
        {
            // Если нет отдельного контроллера, используем Rigidbody2D
            Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * arrowSpeed;
            }
            else
            {
                Debug.LogWarning("Arrow prefab has no ArrowController or Rigidbody2D!");
            }
        }
    }

    // Для отладки в редакторе
    void OnDrawGizmos()
    {
        if (spawnPositions != null)
        {
            Gizmos.color = Color.red;
            foreach (Transform pos in spawnPositions)
            {
                if (pos != null)
                    Gizmos.DrawWireSphere(pos.position, 0.5f);
            }
        }
    }
}