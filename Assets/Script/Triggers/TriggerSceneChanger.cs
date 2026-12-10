using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerSceneChanger : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private GameObject object1; // Объект, активируемый при входе в триггер
    [SerializeField] private GameObject object2; // Объект, активируемый если нет ключа
    [SerializeField] private string requiredItemName = "Key"; // Название нужного предмета
    [SerializeField] private string sceneToLoad; // Название сцены для загрузки
    
    private bool isPlayerInTrigger = false;
    private InventorySystem inventory;

    private void Start()
    {
        // Находим инвентарь в сцене
        inventory = FindObjectOfType<InventorySystem>();
        
        // Деактивируем объекты на старте (на всякий случай)
        if (object1 != null) object1.SetActive(false);
        if (object2 != null) object2.SetActive(false);
    }

    private void Update()
    {
        if (isPlayerInTrigger && Input.GetKeyDown(KeyCode.E))
        {
            TryChangeScene();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
            if (object1 != null) object1.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
            if (object1 != null) object1.SetActive(false);
            if (object2 != null) object2.SetActive(false);
        }
    }

    private void TryChangeScene()
    {
        bool hasKey = CheckInventoryForKey();
        
        if (hasKey)
        {
            // Загружаем новую сцену
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                inventory.SaveInventory();
                SceneManager.LoadScene(sceneToLoad);
            }
        }
        else
        {
            // Активируем объект №2 если ключа нет
            if (object2 != null) object2.SetActive(true);
        }
    }

    private bool CheckInventoryForKey()
    {
        if (inventory == null) return false;
        
        // Проверяем все слоты инвентаря
        for (int i = 0; i < inventory.slots.Length; i++)
        {
            GameObject item = inventory.GetItemInSlot(i);
            if (item != null && item.name.Contains(requiredItemName))
            {
                return true;
            }
        }
        
        return false;
    }
}