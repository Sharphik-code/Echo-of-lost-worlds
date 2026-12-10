using UnityEngine;
using System.Collections; // ДОБАВЛЕНО: для работы IEnumerator
using System.Threading.Tasks;
using System.Collections.Generic;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public Transform Camer;
    public Transform[] spawnPoints;        // Список точек спавна (индексы: 0, 1,...)

    void Start()
    {
        StartCoroutine(StartWithDelay());
    }

    // Если не хотите добавлять using System.Collections, 
    // можно написать явно: public System.Collections.IEnumerator StartWithDelay()
    public IEnumerator StartWithDelay()
    {
        yield return new WaitForSeconds(0f);
        
        // Загружаем сохраненную точку спавна для текущего слота
        int currentSlot = SaveManager.CurrentSlot;
        string key = $"SpawnPointIndex_slot{currentSlot}";
        int index = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : 0; // По умолчанию 0

        // Запись в GameManager (если используется)
        GameManager.spawnPointIndex = index;

        // Проверяем, что индекс корректен и точка существует
        if (index >= 0 && index < spawnPoints.Length && spawnPoints[index] != null)
        {
            player.position = spawnPoints[index].position;
            player.rotation = spawnPoints[index].rotation;
            Debug.Log($"Игрок перемещен в точку {index} (слот {currentSlot})");

            if (Camer != null)
            {
                Camer.position = spawnPoints[index].position;
                Camer.rotation = spawnPoints[index].rotation;
                Debug.Log($"Камера перемещена в точку {index}");
            }
        }
        else
        {
            Debug.LogWarning($"Неверный индекс точки спавна: {index} (слот {currentSlot}). Игрок оставлен на месте.");
        }
    }
}
