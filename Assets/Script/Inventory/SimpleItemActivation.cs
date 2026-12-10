using UnityEngine;

public class SimpleItemActivation : MonoBehaviour
{
    [Header("Настройки предмета")]
    public GameObject requiredItemPrefab; // Префаб предмета для проверки
    public int requiredCount = 1;         // Нужное количество
    
    [Header("Объекты для активации")]
    public GameObject objectToActivate;           // Одиночный объект (для обратной совместимости)
    public GameObject[] objectsToActivate;        // Массив объектов
    
    [Header("Настройки активации")]
    public ActivationMode activationMode = ActivationMode.ActivateAll;
    public bool invertActivation = false;         // Инвертировать логику активации
    
    [Header("Настройки проверки")]
    public bool checkOnStart = true;
    public float checkInterval = 1f;
    
    private InventorySystem inventorySystem;
    private float checkTimer;

    public enum ActivationMode
    {
        ActivateAll,        // Активировать все объекты
        ActivateSequentially // Активировать по одному в зависимости от количества предметов
    }

    private void Start()
    {
        // Находим систему инвентаря
        inventorySystem = FindObjectOfType<InventorySystem>();
        
        if (inventorySystem == null)
        {
            Debug.LogError("InventorySystem не найдена!");
            return;
        }
        
        if (checkOnStart)
        {
            CheckItemAndActivate();
        }
    }

    private void Update()
    {
        if (inventorySystem == null) return;
        
        // Периодическая проверка
        if (checkInterval > 0)
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer <= 0)
            {
                CheckItemAndActivate();
                checkTimer = checkInterval;
            }
        }
    }

    public void CheckItemAndActivate()
    {
        if (requiredItemPrefab == null)
        {
            Debug.LogWarning("Не установлен requiredItemPrefab!");
            return;
        }

        bool hasRequiredItems = HasRequiredItem(requiredItemPrefab, requiredCount);
        int itemCount = GetItemCount(requiredItemPrefab);
        
        // Применяем инверсию если нужно
        bool shouldActivate = invertActivation ? !hasRequiredItems : hasRequiredItems;
        
        // Активируем объекты в зависимости от режима
        ActivateObjects(shouldActivate, itemCount);
        
        Debug.Log($"Предмет '{requiredItemPrefab.name}' (x{requiredCount}): {(hasRequiredItems ? "ЕСТЬ" : "НЕТ")}, Объектов активировано: {GetActivatedCount()}");
    }

    private void ActivateObjects(bool shouldActivate, int itemCount = 0)
    {
        // Обработка одиночного объекта (для обратной совместимости)
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(shouldActivate);
        }

        // Обработка массива объектов
        if (objectsToActivate != null && objectsToActivate.Length > 0)
        {
            switch (activationMode)
            {
                case ActivationMode.ActivateAll:
                    // Активируем все объекты если условие выполнено
                    foreach (var obj in objectsToActivate)
                    {
                        if (obj != null) obj.SetActive(shouldActivate);
                    }
                    break;
                    
                case ActivationMode.ActivateSequentially:
                    // Активируем объекты в зависимости от количества предметов
                    for (int i = 0; i < objectsToActivate.Length; i++)
                    {
                        if (objectsToActivate[i] != null)
                        {
                            // Активируем объект если его индекс меньше количества предметов
                            bool activateThis = (i < itemCount) && shouldActivate;
                            if (invertActivation) activateThis = !activateThis;
                            objectsToActivate[i].SetActive(activateThis);
                        }
                    }
                    break;
            }
        }
    }

    private bool HasRequiredItem(GameObject itemPrefab, int count = 1)
    {
        if (inventorySystem == null || inventorySystem.slots == null)
            return false;

        int totalCount = 0;
        string requiredItemName = itemPrefab.name.Replace("(Clone)", "").Trim();

        // Проверяем все слоты инвентаря
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject slotItem = inventorySystem.GetItemInSlot(i);
            if (slotItem != null)
            {
                string slotItemName = slotItem.name.Replace("(Clone)", "").Trim();
                if (slotItemName == requiredItemName)
                {
                    int quantityInSlot = inventorySystem.GetQuantityInSlot(i);
                    totalCount += quantityInSlot;
                    
                    if (totalCount >= count)
                        return true;
                }
            }
        }

        return totalCount >= count;
    }

    // Метод для принудительной проверки из других скриптов
    public void ForceCheck()
    {
        CheckItemAndActivate();
    }

    // Метод для установки нового предмета
    public void SetRequiredItem(GameObject newItemPrefab, int newCount = 1)
    {
        requiredItemPrefab = newItemPrefab;
        requiredCount = newCount;
        CheckItemAndActivate();
    }

    // Метод для проверки количества определённого предмета
    public int GetItemCount(GameObject itemPrefab)
    {
        if (inventorySystem == null || itemPrefab == null) return 0;

        int totalCount = 0;
        string requiredItemName = itemPrefab.name.Replace("(Clone)", "").Trim();

        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject slotItem = inventorySystem.GetItemInSlot(i);
            if (slotItem != null)
            {
                string slotItemName = slotItem.name.Replace("(Clone)", "").Trim();
                if (slotItemName == requiredItemName)
                {
                    totalCount += inventorySystem.GetQuantityInSlot(i);
                }
            }
        }

        return totalCount;
    }

    // Получить количество активированных объектов
    public int GetActivatedCount()
    {
        int count = 0;
        
        if (objectToActivate != null && objectToActivate.activeSelf) 
            count++;
            
        if (objectsToActivate != null)
        {
            foreach (var obj in objectsToActivate)
            {
                if (obj != null && obj.activeSelf) count++;
            }
        }
        
        return count;
    }

    // Активировать все объекты принудительно
    public void ActivateAllObjects()
    {
        if (objectToActivate != null) objectToActivate.SetActive(true);
        if (objectsToActivate != null)
        {
            foreach (var obj in objectsToActivate)
            {
                if (obj != null) obj.SetActive(true);
            }
        }
    }

    // Деактивировать все объекты принудительно
    public void DeactivateAllObjects()
    {
        if (objectToActivate != null) objectToActivate.SetActive(false);
        if (objectsToActivate != null)
        {
            foreach (var obj in objectsToActivate)
            {
                if (obj != null) obj.SetActive(false);
            }
        }
    }

    // Метод для отладки - показывает все предметы в инвентаре
    public void DebugInventory()
    {
        if (inventorySystem == null) return;

        Debug.Log("=== ДЕБАГ ИНВЕНТАРЯ ===");
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject slotItem = inventorySystem.GetItemInSlot(i);
            int quantity = inventorySystem.GetQuantityInSlot(i);
            
            if (slotItem != null)
            {
                Debug.Log($"Слот {i}: {slotItem.name} x{quantity}");
            }
            else
            {
                Debug.Log($"Слот {i}: ПУСТО");
            }
        }
        Debug.Log("=====================");
    }

    private void OnValidate()
    {
        // Автоматическое обновление названия в инспекторе
        if (requiredItemPrefab == null)
        {
            gameObject.name = "Item Activation Checker";
        }
        else
        {
            gameObject.name = $"Check: {requiredItemPrefab.name} x{requiredCount}";
        }
    }

    // Визуализация в редакторе
    private void OnDrawGizmos()
    {
        // Рисуем связи с объектами
        Gizmos.color = Color.blue;
        if (objectToActivate != null)
        {
            Gizmos.DrawLine(transform.position, objectToActivate.transform.position);
            Gizmos.color = objectToActivate.activeSelf ? Color.green : Color.red;
            Gizmos.DrawWireCube(objectToActivate.transform.position, Vector3.one * 0.3f);
        }

        if (objectsToActivate != null)
        {
            for (int i = 0; i < objectsToActivate.Length; i++)
            {
                if (objectsToActivate[i] != null)
                {
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawLine(transform.position, objectsToActivate[i].transform.position);
                    Gizmos.color = objectsToActivate[i].activeSelf ? Color.green : Color.red;
                    Gizmos.DrawWireSphere(objectsToActivate[i].transform.position, 0.2f);
                    
                    // Подписываем индекс объекта
                    #if UNITY_EDITOR
                    UnityEditor.Handles.Label(objectsToActivate[i].transform.position + Vector3.up * 0.3f, i.ToString());
                    #endif
                }
            }
        }
    }
}