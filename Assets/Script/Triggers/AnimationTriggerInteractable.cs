using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class AnimationTriggerLocalizedStrings
{
    public string languageCode = "ru";
    public string defaultHint = "Нажмите E, чтобы взаимодействовать";
    public string noItemHint = "";
}

public class AnimationTriggerInteractable : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 2f;
    public KeyCode interactionKey = KeyCode.E;
    public GameObject requiredItemPrefab;

    [Header("UI Hints (русский, запасной)")]
    public string defaultHint = "Нажмите E, чтобы взаимодействовать";
    public string noItemHint = "";

    [Header("Локализация подсказок")]
    public List<AnimationTriggerLocalizedStrings> localizedStrings = new List<AnimationTriggerLocalizedStrings>();

    [Header("UI Elements")]
    public GameObject hintUI;
    public Text hintText;

    [Header("Animation Targets")]
    public Animator firstAnimator;
    public string firstTriggerName = "Activate";
    public Animator secondAnimator;
    public string secondTriggerName = "Activate";

    private Transform playerTransform;
    private bool isPlayerNear = false;
    private bool isActivated = false;
    private InventorySystem inventorySystem;

    public GameObject GO;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        inventorySystem = FindObjectOfType<InventorySystem>();
        
        if (hintUI != null)
            hintUI.SetActive(false);

        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        if (isPlayerNear && !isActivated)
            UpdateHintText();
    }

    private AnimationTriggerLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Русский как запасной
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Если список пуст – возвращаем русские значения по умолчанию
        return new AnimationTriggerLocalizedStrings();
    }

    private void Update()
    {
        if (isActivated) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distance <= interactionDistance)
        {
            if (!isPlayerNear)
                OnPlayerEnter();
            
            if (Input.GetKeyDown(interactionKey))
                OnInteract();
        }
        else if (isPlayerNear)
        {
            OnPlayerExit();
        }
    }

    private void OnPlayerEnter()
    {
        isPlayerNear = true;
        if (hintUI != null)
        {
            hintUI.SetActive(true);
            UpdateHintText();
        }
    }

    private void OnPlayerExit()
    {
        isPlayerNear = false;
        if (hintUI != null)
            hintUI.SetActive(false);
    }

    private void UpdateHintText()
    {
        if (hintText == null) return;

        AnimationTriggerLocalizedStrings loc = GetLocalization();
        hintText.text = HasRequiredItem() ? loc.defaultHint : loc.noItemHint;
    }

    private bool HasRequiredItem()
    {
        if (requiredItemPrefab == null) return true;
        if (inventorySystem == null) return false;
        
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject item = inventorySystem.GetItemInSlot(i);
            if (item != null && item.name.Replace("(Clone)", "") == requiredItemPrefab.name)
            {
                return true;
            }
        }
        return false;
    }

    private void OnInteract()
    {
        if (!HasRequiredItem())
        {
            Debug.Log("Player doesn't have the required item");
            return;
        }

        if (firstAnimator != null) firstAnimator.SetTrigger(firstTriggerName);
        if (secondAnimator != null) secondAnimator.SetTrigger(secondTriggerName);

        InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
        if (inventoryManager != null)
        {
            inventoryManager.RemoveItem(requiredItemPrefab);
        }
        GO.SetActive(false);
        isActivated = true;
        if (hintUI != null) hintUI.SetActive(false);
        Debug.Log("Animation activated and item consumed!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}