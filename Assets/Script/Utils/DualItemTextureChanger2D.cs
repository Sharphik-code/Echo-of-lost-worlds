using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class DualItemChangerLocalizedStrings
{
    public string languageCode = "ru";
    public string defaultHint = "Нажмите E чтобы соединить предметы";
    public string missingItemsHint = "Нужны два определённых предмета";
    public string alreadyUsedHint = "Уже соединено";
}

public class DualItemTextureChanger2D : MonoBehaviour
{
    [Header("Настройки взаимодействия")]
    public float interactionDistance = 2f;
    public KeyCode interactionKey = KeyCode.E;
    public GameObject requiredItem1;
    public GameObject requiredItem2;
    public int requiredCount = 2;

    [Header("Подсказки (русский, запасной)")]
    public string defaultHint = "Нажмите E чтобы соединить предметы";
    public string missingItemsHint = "Нужны два определённых предмета";
    public string alreadyUsedHint = "Уже соединено";

    [Header("Локализация подсказок")]
    public List<DualItemChangerLocalizedStrings> localizedStrings = new List<DualItemChangerLocalizedStrings>();

    [Header("UI подсказки")]
    public GameObject hintUI;
    public Text hintText;

    [Header("Изменение спрайта")]
    public SpriteRenderer targetSpriteRenderer;
    public Sprite newSprite;

    [Header("Компоненты для отключения")]
    public BoxCollider2D boxColliderToDisable;

    private Transform playerTransform;
    private bool isPlayerNear = false;
    private bool isActivated = false;
    private InventorySystem inventorySystem;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        inventorySystem = FindObjectOfType<InventorySystem>();
        
        if (hintUI != null) hintUI.SetActive(false);
        if (targetSpriteRenderer == null) targetSpriteRenderer = GetComponent<SpriteRenderer>();
        if (boxColliderToDisable == null) boxColliderToDisable = GetComponent<BoxCollider2D>();

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        // Обновляем подсказку, если игрок рядом
        if (isPlayerNear && !isActivated)
        {
            UpdateHintText();
        }
        else if (isActivated && hintText != null)
        {
            hintText.text = GetLocalizedString("alreadyUsed");
        }
    }

    private DualItemChangerLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Ищем русский
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        return new DualItemChangerLocalizedStrings();
    }

    private string GetLocalizedString(string key)
    {
        DualItemChangerLocalizedStrings loc = GetLocalization();

        switch (key)
        {
            case "default":
                return loc.defaultHint;
            case "missing":
                return loc.missingItemsHint;
            case "alreadyUsed":
                return loc.alreadyUsedHint;
            default:
                return "";
        }
    }

    private void Update()
    {
        if (isActivated) return;
        if (playerTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distance <= interactionDistance)
        {
            if (!isPlayerNear) OnPlayerEnter();
            
            if (Input.GetKeyDown(interactionKey)) OnInteract();
        }
        else if (isPlayerNear) OnPlayerExit();
    }

    private void OnPlayerEnter()
    {
        isPlayerNear = true;
        if (hintUI != null)
        {
            hintUI.SetActive(true);
            UpdateHintText();
        }
        Debug.Log("Player entered interaction zone");
    }

    private void OnPlayerExit()
    {
        isPlayerNear = false;
        if (hintUI != null) hintUI.SetActive(false);
    }

    private void UpdateHintText()
    {
        if (hintText == null) return;

        bool hasItems = HasRequiredItems();
        hintText.text = hasItems ? GetLocalizedString("default") : GetLocalizedString("missing");
    }

    private bool HasRequiredItems()
    {
        if (requiredItem1 == null || requiredItem2 == null)
        {
            Debug.LogError("Required items not assigned!");
            return false;
        }

        if (inventorySystem == null)
        {
            Debug.LogError("InventorySystem not found!");
            return false;
        }

        int totalRequiredItems = 0;
        string requiredItemName = requiredItem1.name.Replace("(Clone)", "").Trim();

        Debug.Log($"Checking for {requiredCount} items of type: {requiredItemName}");

        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject item = inventorySystem.GetItemInSlot(i);
            if (item != null)
            {
                string cleanName = item.name.Replace("(Clone)", "").Trim();
                if (cleanName == requiredItemName)
                {
                    totalRequiredItems += inventorySystem.GetQuantityInSlot(i);
                    Debug.Log($"Found {inventorySystem.GetQuantityInSlot(i)} in slot {i}");
                }
            }
        }

        Debug.Log($"Total required items found: {totalRequiredItems}/{requiredCount}");
        return totalRequiredItems >= requiredCount;
    }

    private void RemoveRequiredItems()
    {
        if (inventorySystem == null) return;

        string requiredItemName = requiredItem1.name.Replace("(Clone)", "").Trim();
        int itemsToRemove = requiredCount;

        Debug.Log($"Removing {itemsToRemove} items of type: {requiredItemName}");

        for (int i = 0; i < inventorySystem.slots.Length && itemsToRemove > 0; i++)
        {
            GameObject item = inventorySystem.GetItemInSlot(i);
            if (item != null)
            {
                string cleanName = item.name.Replace("(Clone)", "").Trim();
                if (cleanName == requiredItemName)
                {
                    int quantityInSlot = inventorySystem.GetQuantityInSlot(i);
                    int removeFromThisSlot = Mathf.Min(quantityInSlot, itemsToRemove);
                    
                    if (quantityInSlot > removeFromThisSlot)
                    {
                        inventorySystem.slots[i].quantity -= removeFromThisSlot;
                    }
                    else
                    {
                        inventorySystem.slots[i].itemPrefab = null;
                        inventorySystem.slots[i].quantity = 0;
                    }
                    
                    itemsToRemove -= removeFromThisSlot;
                    Debug.Log($"Removed {removeFromThisSlot} items from slot {i}");
                }
            }
        }

        inventorySystem.NotifyInventoryChanged();
        inventorySystem.SaveInventory();
    }

    private void ChangeSprite()
    {
        if (targetSpriteRenderer != null && newSprite != null)
        {
            targetSpriteRenderer.sprite = newSprite;
            Debug.Log("Sprite changed successfully!");
        }
        else
        {
            Debug.LogWarning("SpriteRenderer or new sprite is not assigned properly");
            if (targetSpriteRenderer == null) Debug.LogWarning("TargetSpriteRenderer is null");
            if (newSprite == null) Debug.LogWarning("NewSprite is null");
        }
    }

    private void DisableCollider()
    {
        if (boxColliderToDisable != null)
        {
            boxColliderToDisable.enabled = false;
            Debug.Log("BoxCollider2D disabled");
        }
        else
        {
            Debug.LogWarning("BoxCollider2D not found to disable");
        }
    }

    private void OnInteract()
    {
        Debug.Log("Interact button pressed");

        if (!HasRequiredItems())
        {
            Debug.Log("Player doesn't have required items");
            return;
        }

        ChangeSprite();
        DisableCollider();
        RemoveRequiredItems();

        isActivated = true;

        if (hintText != null) hintText.text = GetLocalizedString("alreadyUsed");
        if (hintUI != null) hintUI.SetActive(false);

        Debug.Log("Interaction completed successfully!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}