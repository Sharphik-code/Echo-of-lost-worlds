using UnityEngine;

public class PlayerTriggerActivator2D : MonoBehaviour
{
    [SerializeField] private GameObject[] targetObjects; // Массив объектов для включения/выключения
    public GameObject TestPan;
    [SerializeField] private string playerTag = "Player"; // Тег игрока
    
    private void Start()
    {
        // Проверяем, что массив объектов назначен
        if (targetObjects == null || targetObjects.Length == 0)
        {
            Debug.LogWarning("Target objects array is empty or not assigned in " + gameObject.name);
            return;
        }
        if (TestPan != null)
            TestPan.SetActive(false);
        // Изначально выключаем все объекты (опционально)
        SetAllObjectsActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что вошедший объект - игрок
        if (other.CompareTag(playerTag))
        {

            if (TestPan != null)
                TestPan.SetActive(true);
            // Включаем все объекты
            SetAllObjectsActive(true);
            Debug.Log($"Player entered trigger - activating {targetObjects.Length} objects");
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        // Проверяем, что вышедший объект - игрок
        if (other.CompareTag(playerTag))
        {
            if (TestPan != null)
                TestPan.SetActive(false);

            // Выключаем все объекты
            SetAllObjectsActive(false);
            Debug.Log($"Player exited trigger - deactivating {targetObjects.Length} objects");
        }
    }
    
    // Метод для установки состояния всех объектов
    private void SetAllObjectsActive(bool isActive)
    {
        if (targetObjects == null) return;
        
        foreach (GameObject obj in targetObjects)
        {
            if (obj != null)
            {
                obj.SetActive(isActive);
            }
        }
    }
}