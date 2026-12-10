using UnityEngine;

public class SingleItemAutoActivator2D : MonoBehaviour
{
    [Header("Настройки взаимодействия")]
    public float activationDistance = 2f;
    public GameObject requiredItem;

    [Header("Объекты для активации")]
    public GameObject[] objectsToActivate;

    private Transform playerTransform;
    private bool isActivated = false;
    private InventorySystem inventorySystem;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        inventorySystem = FindObjectOfType<InventorySystem>();
    }

    private void Update()
    {
        if (isActivated) return;

        if (playerTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distance <= activationDistance)
        {
            CheckAndActivate();
        }
    }

    private bool HasRequiredItem()
    {
        if (requiredItem == null)
        {
            Debug.LogError("Required item not assigned!");
            return false;
        }

        if (inventorySystem == null)
        {
            Debug.LogError("InventorySystem not found!");
            return false;
        }

        string requiredItemName = requiredItem.name.Replace("(Clone)", "").Trim();

        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject item = inventorySystem.GetItemInSlot(i);
            if (item != null)
            {
                string cleanName = item.name.Replace("(Clone)", "").Trim();
                if (cleanName == requiredItemName)
                {
                    Debug.Log($"Required item found: {requiredItemName}");
                    return true;
                }
            }
        }

        Debug.Log($"Required item not found: {requiredItemName}");
        return false;
    }

    private void RemoveRequiredItem()
    {
        if (inventorySystem == null) return;

        string requiredItemName = requiredItem.name.Replace("(Clone)", "").Trim();

        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject item = inventorySystem.GetItemInSlot(i);
            if (item != null)
            {
                string cleanName = item.name.Replace("(Clone)", "").Trim();
                if (cleanName == requiredItemName)
                {
                    inventorySystem.slots[i].itemPrefab = null;
                    inventorySystem.slots[i].quantity = 0;
                    
                    inventorySystem.NotifyInventoryChanged();
                    inventorySystem.SaveInventory();
                    
                    Debug.Log($"Required item removed: {requiredItemName}");
                    return;
                }
            }
        }
    }

    private void ActivateObjects()
    {
        if (objectsToActivate != null && objectsToActivate.Length > 0)
        {
            foreach (GameObject obj in objectsToActivate)
            {
                if (obj != null)
                {
                    obj.SetActive(true);
                    Debug.Log($"Activated object: {obj.name}");
                }
            }
        }
        else
        {
            Debug.LogWarning("No objects assigned to activate");
        }
    }

    private void CheckAndActivate()
    {
        if (HasRequiredItem())
        {
            // Активируем массив объектов
            ActivateObjects();
            
            // Удаляем предмет из инвентаря
            RemoveRequiredItem();
            
            isActivated = true;
            
            Debug.Log("Auto-activation completed successfully!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}