using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class WeaponShopUI : MonoBehaviour
{
    [System.Serializable]
    public struct WeaponOffer
    {
        public string offerName;
        public GameObject weaponPrefab;
        public GameObject[] requiredPrefabs;
        public int price;
        public Button purchaseButton;
    }

    [Header("Offers")]
    public WeaponOffer[] offers;

    [Header("References")]
    public InventorySystem inventorySystem;
    public MoneyText1 moneyText1;
    public MoneyText moneyText;
    public GameObject shopCanvas;

    [Header("Workbench Outline")]
    public GameObject workbenchOutline;   // Ƹ���� ������� ��������

    [Header("Craft Settings")]
    public float holdDuration = 1.0f;     // ������� ����� ���������� ������
    

    private void Start()
    {
        // ������ �������� onClick ��������� ���������� ��������� �� ������ ������
        foreach (var offer in offers)
        {
            if (offer.purchaseButton != null)
            {
                // ������� ������ ���������, ���� ��� ���� ��������� � ����������
                offer.purchaseButton.onClick.RemoveAllListeners();

                // ��������� ���������, ����������� ����������
                HoldButtonHandler handler = offer.purchaseButton.gameObject.GetComponent<HoldButtonHandler>();
                if (handler == null)
                    handler = offer.purchaseButton.gameObject.AddComponent<HoldButtonHandler>();

                handler.Initialize(this, offer, holdDuration);
            }
        }
    }

    private void OnEnable()
    {
        // ��� �������� ������� �������� ������� ��������
        if (workbenchOutline != null)
            workbenchOutline.SetActive(true);
    }

    private void OnDisable()
    {
        // ��� �������� ������� ��������� �������
        if (workbenchOutline != null)
            workbenchOutline.SetActive(false);
    }

    /// <summary>
    /// ���������, ������� �� ����� � ���� ����������� ��������� ��� ������� ������.
    /// �� ������� �������� � �� ��������� ������.
    /// </summary>
    public bool CanPurchase(WeaponOffer offer)
    {
        // �������� �����
        int cost = offer.price;
        bool hasMoney = (moneyText1 != null && MoneyText1.Coins >= cost) ||
                        (moneyText != null && MoneyText.Coins >= cost);

        if (!hasMoney)
            return false;

        // �������� ������� ���� ��������� ��������� (��� ��������)
        if (offer.requiredPrefabs != null && offer.requiredPrefabs.Length > 0)
        {
            List<int> tempFoundSlots = new List<int>();
            foreach (GameObject reqPrefab in offer.requiredPrefabs)
            {
                int slotIndex = FindItemExcludingSlots(reqPrefab, tempFoundSlots);
                if (slotIndex == -1)
                    return false;
                tempFoundSlots.Add(slotIndex);
            }
        }

        return true;
    }

    /// <summary>
    /// ��������� �������/�����: ������� �������, ��������� ������, ����� �������.
    /// ���������� ������ ����� ��������� ��������� � �������� CanPurchase.
    /// </summary>
    public void TryPurchase(WeaponOffer offer)
    {
        // �������������� ��������� (�� ������, ���� ������� ������� �� ����� ���������)
        if (!CanPurchase(offer))
        {
            Debug.Log("������� ����������, ������� ����������");
            return;
        }

        int cost = offer.price;

        // ������� �������
        if (offer.requiredPrefabs != null && offer.requiredPrefabs.Length > 0)
        {
            List<int> foundSlots = new List<int>();
            foreach (GameObject reqPrefab in offer.requiredPrefabs)
            {
                int slotIndex = FindItemExcludingSlots(reqPrefab, foundSlots);
                if (slotIndex != -1)
                    foundSlots.Add(slotIndex);
            }

            foreach (int index in foundSlots)
            {
                inventorySystem.RemoveItemFromSlot(index);
            }
        }

        // ����� ���������
        bool added = inventorySystem.GiveItem(offer.weaponPrefab);
        if (!added)
        {
            Debug.LogWarning("��������� �����, ������� �� ��������. ������� �������!");
            // ����� ����� ����������� ������� ��������, ���� �����.
            return;
        }

        // ��������� ������
        if (moneyText != null) MoneyText.Coins -= cost;
        if (moneyText1 != null) MoneyText1.Coins -= cost;

        if (moneyText1 != null) moneyText1.Update();

        Debug.Log($"������� �������/������� {offer.weaponPrefab.name}!");
    }

    // ����� ����� � ���������, �������� ��� ������� �����
    private int FindItemExcludingSlots(GameObject prefab, List<int> excludedSlots)
    {
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            if (excludedSlots.Contains(i)) continue;
            if (inventorySystem.GetItemInSlot(i) == prefab)
                return i;
        }
        return -1;
    }
}

/// <summary>
/// ��������� �� ������ �������. ��������� ��������� � �������� ������,
/// ������ � ����������� ��� �������� ��������.
/// </summary>
public class HoldButtonHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private WeaponShopUI shop;
    private WeaponShopUI.WeaponOffer offer;
    private float holdDuration;
    private Image buttonImage;
    private Color originalColor;
    private bool isHolding = false;
    private Coroutine holdRoutine;
    private Coroutine errorRoutine;
    private Button button;

    [Header("Error Shake Settings")]
    [SerializeField] private Color errorColor = new Color(0.9f, 0.2f, 0.2f, 1f);
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeIntensity = 0f;
    [SerializeField] private float shakeFrequency = 40f;

    public void Initialize(WeaponShopUI shop, WeaponShopUI.WeaponOffer offer, float duration)
    {
        this.shop = shop;
        this.offer = offer;
        this.holdDuration = duration;

        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        if (button != null)
        {
            button.transition = Selectable.Transition.None;
        }

        if (buttonImage != null)
            originalColor = buttonImage.color;
        else
            originalColor = Color.white;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (shop == null) return;

        if (errorRoutine != null) StopCoroutine(errorRoutine);
        if (holdRoutine != null) StopCoroutine(holdRoutine);
        ResetButtonColor();

        if (!shop.CanPurchase(offer))
        {
            errorRoutine = StartCoroutine(ErrorShakeRed());
            return;
        }

        isHolding = true;
        holdRoutine = StartCoroutine(HoldProgress());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHolding)
        {
            isHolding = false;
            if (holdRoutine != null)
            {
                StopCoroutine(holdRoutine);
                holdRoutine = null;
            }
            ResetButtonColor();
        }
    }

    private IEnumerator HoldProgress()
    {
        float timer = 0f;
        Color targetGreen = new Color(0.3f, 0.8f, 0.3f, originalColor.a);

        while (timer < holdDuration)
        {
            timer += Time.deltaTime;
            float t = timer / holdDuration;
            if (buttonImage != null)
                buttonImage.color = Color.Lerp(originalColor, targetGreen, t);
            yield return null;
        }

        if (buttonImage != null)
            buttonImage.color = targetGreen;

        shop.TryPurchase(offer);
        isHolding = false;
        holdRoutine = null;

        yield return new WaitForSeconds(0.1f);
        ResetButtonColor();
    }

    private IEnumerator ErrorShakeRed()
    {
        // Применяем цвет ошибки (сохраняя оригинальную альфу)
        Color targetColor = new Color(errorColor.r, errorColor.g, errorColor.b, originalColor.a);
        if (buttonImage != null)
            buttonImage.color = targetColor;

        RectTransform rect = GetComponent<RectTransform>();
        Vector3 originalPos = rect.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float currentAmp = shakeIntensity * (1f - elapsed / shakeDuration);
            float xOffset = Mathf.Sin(elapsed * shakeFrequency) * currentAmp;
            rect.localPosition = originalPos + new Vector3(xOffset, 0f, 0f);
            yield return null;
        }

        rect.localPosition = originalPos;
        if (buttonImage != null)
            buttonImage.color = originalColor;
    }

    private void ResetButtonColor()
    {
        if (buttonImage != null)
            buttonImage.color = originalColor;
    }
}