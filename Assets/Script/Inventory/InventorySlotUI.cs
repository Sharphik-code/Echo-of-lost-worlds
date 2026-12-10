using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    public Image iconImage;
    public Image backgroundImage;
    public Text countText;
    public Text nameText;

    [Header("Buttons")]
    public Button dropButton;
    public Button infoButton;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    [Header("Selection Animation")]
    public float selectedScale = 1.2f;
    public float animationDuration = 0.2f;

    private InventorySystem inventory;
    private InventoryManager manager;
    private Vector3 originalScale;
    private Coroutine currentAnimation;
    private bool isSelected = false;
    private GameObject currentItem;

    private void Awake()
    {
        if (iconImage != null)
        {
            originalScale = iconImage.transform.localScale;
        }

        if (GetComponent<Image>() == null)
        {
            var image = gameObject.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.01f);
            image.raycastTarget = true;
        }
    }

    private void Start()
    {
        if (manager == null)
        {
            manager = FindObjectOfType<InventoryManager>();
            if (manager == null)
                Debug.LogError("InventoryManager not found in scene!");
        }

        if (dropButton != null)
        {
            dropButton.onClick.RemoveAllListeners();
            dropButton.onClick.AddListener(OnDropButtonClicked);
        }
        if (infoButton != null)
        {
            infoButton.onClick.RemoveAllListeners();
            infoButton.onClick.AddListener(OnInfoButtonClicked);
        }
    }

    public void Initialize(InventorySystem invSystem, InventoryManager invManager, int index)
    {
        inventory = invSystem;
        manager = invManager;

        if (backgroundImage != null)
            backgroundImage.color = normalColor;

        if (dropButton != null)
        {
            dropButton.onClick.RemoveAllListeners();
            dropButton.onClick.AddListener(OnDropButtonClicked);
        }
        if (infoButton != null)
        {
            infoButton.onClick.RemoveAllListeners();
            infoButton.onClick.AddListener(OnInfoButtonClicked);
        }

        ClearSlot();
    }

    public void UpdateSlot(GameObject itemPrefab, int quantity)
    {
        currentItem = itemPrefab;
        if (itemPrefab != null)
        {
            Item item = itemPrefab.GetComponent<Item>();
            if (item != null)
            {
                if (iconImage != null)
                {
                    iconImage.sprite = item.icon;
                    iconImage.enabled = true;

                    if (!isSelected)
                    {
                        iconImage.transform.localScale = originalScale;
                    }
                }

                if (nameText != null)
                {
                    nameText.text = item.GetLocalizedName();  // ← ЛОКАЛИЗАЦИЯ
                    nameText.enabled = true;
                }

                if (countText != null)
                {
                    if (quantity > 1)
                    {
                        countText.text = quantity.ToString();
                        countText.enabled = true;
                    }
                    else
                    {
                        countText.enabled = false;
                    }
                }
                return;
            }
        }
        ClearSlot();
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;

        if (backgroundImage != null)
            backgroundImage.color = selected ? selectedColor : normalColor;

        if (iconImage != null && iconImage.enabled && iconImage.sprite != null)
        {
            Vector3 targetScale = selected ? originalScale * selectedScale : originalScale;
            StartScaleAnimation(targetScale);
        }
        else if (!selected && iconImage != null)
        {
            iconImage.transform.localScale = originalScale;
        }
    }

    private void ClearSlot()
    {
        currentItem = null;
        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
            iconImage.transform.localScale = originalScale;
        }

        if (countText != null)
            countText.enabled = false;

        if (nameText != null)
            nameText.enabled = false;

        isSelected = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        int slotIndex = transform.GetSiblingIndex();
        if (slotIndex != 10)
            inventory?.SelectSlot(slotIndex);
    }

    private void OnDropButtonClicked()
    {
        int slotIndex = transform.GetSiblingIndex();
        Debug.Log($"Drop button clicked in slot {slotIndex}");
        if (manager == null)
        {
            Debug.LogError("Manager is null, cannot drop");
            return;
        }
        manager.ShowDropConfirmation(currentItem, slotIndex);
    }

    private void OnInfoButtonClicked()
    {
        int slotIndex = transform.GetSiblingIndex();
        Debug.Log($"Info button clicked in slot {slotIndex}");
        if (manager == null)
        {
            Debug.LogError("Manager is null, cannot show info");
            return;
        }
        manager.ShowItemInfo(currentItem, slotIndex);
    }

    private void StartScaleAnimation(Vector3 targetScale)
    {
        if (iconImage == null) return;

        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }

        currentAnimation = StartCoroutine(AnimateIconScale(targetScale));
    }

    private IEnumerator AnimateIconScale(Vector3 targetScale)
    {
        if (iconImage == null) yield break;

        Vector3 startScale = iconImage.transform.localScale;
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / animationDuration);
            float smoothT = t * t * (3f - 2f * t);
            iconImage.transform.localScale = Vector3.Lerp(startScale, targetScale, smoothT);
            yield return null;
        }

        iconImage.transform.localScale = targetScale;
        currentAnimation = null;
    }

    private void OnDisable()
    {
        if (iconImage != null && !isSelected)
        {
            iconImage.transform.localScale = originalScale;
        }

        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
            currentAnimation = null;
        }
    }

    private void OnDestroy()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
    }
}