using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class InventoryLocalizedStrings
{
    public string languageCode = "ru";
    public string confirmDropTitle = "Вы уверены, что хотите выбросить";
    public string noDescription = "Нет описания.";
}

public class InventoryManager : MonoBehaviour
{
    [Header("Systems")]
    public InventorySystem inventorySystem;
    public InventoryUI inventoryUI;

    [Header("Player References")]
    public HealthSystem playerHealth;
    public UndertaleStyleSwordAttack playerAttack;
    public TopDownCharacterController playerMovement;

    [Header("UI Panels")]
    public GameObject confirmDropPanel;
    public Text confirmDropText;
    public Button confirmDropButton;
    public Button cancelDropButton;
    public GameObject infoPanel;
    public Text infoTitleText;
    public Text infoDescriptionText;
    public Button closeInfoButton;

    [Header("Локализация UI")]
    public List<InventoryLocalizedStrings> uiLocalization = new List<InventoryLocalizedStrings>();

    private int pendingDropSlot = -1;

    private void Start()
    {
        if (confirmDropButton != null)
            confirmDropButton.onClick.AddListener(ConfirmDrop);
        else
            Debug.LogError("confirmDropButton not assigned!");

        if (cancelDropButton != null)
            cancelDropButton.onClick.AddListener(CancelDrop);
        else
            Debug.LogError("cancelDropButton not assigned!");

        if (closeInfoButton != null)
            closeInfoButton.onClick.AddListener(() => infoPanel?.SetActive(false));
        else
            Debug.LogError("closeInfoButton not assigned!");

        InitializeInventory();

        if (inventorySystem != null)
            inventorySystem.OnInventoryChanged += UpdateArmorStats;

        if (confirmDropPanel != null)
            confirmDropPanel.SetActive(false);
        if (infoPanel != null)
            infoPanel.SetActive(false);

        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        UpdateArmorStats();
        if (inventorySystem != null)
            inventorySystem.NotifyInventoryChanged();
    }

    private InventoryLocalizedStrings GetUILocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in uiLocalization)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        foreach (var loc in uiLocalization)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        return new InventoryLocalizedStrings();
    }

    private void InitializeInventory()
    {
        if (inventoryUI == null || inventorySystem == null) return;
        inventoryUI.Initialize(inventorySystem);
        UpdateWeapon();
        UpdateArmorStats();
        LoadArmorEffectsFromCurrentArmor();
    }

    private void Update()
    {
        HandleHotkeys();
        HandleItemUse();
    }

    private void HandleHotkeys()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) { inventorySystem.SelectSlot(0); UpdateWeapon(); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { inventorySystem.SelectSlot(1); UpdateWeapon(); }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { inventorySystem.SelectSlot(2); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha4)) { inventorySystem.SelectSlot(3); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha5)) { inventorySystem.SelectSlot(4); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha6)) { inventorySystem.SelectSlot(5); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha7)) { inventorySystem.SelectSlot(6); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha8)) { inventorySystem.SelectSlot(7); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha9)) { inventorySystem.SelectSlot(8); if (playerAttack != null) playerAttack.DisableAttacks(); }
        if (Input.GetKeyDown(KeyCode.Alpha0)) { inventorySystem.SelectSlot(9); if (playerAttack != null) playerAttack.DisableAttacks(); }
    }

    public void UpdateWeapon()
    {
        if (playerAttack == null) return;
        GameObject weaponPrefab = inventorySystem.GetItemInSlot(inventorySystem.selectedSlot);
        if (weaponPrefab != null)
        {
            Item weapon = weaponPrefab.GetComponent<Item>();
            if (weapon == null) return;
            if (inventorySystem.selectedSlot == 1 && weapon.isRangedWeapon)
            {
                playerAttack.SetRangedWeapon(weapon);
                playerAttack.EnableAttacks();
            }
            else if (inventorySystem.selectedSlot == 0 && weapon.isMeleeWeapon)
            {
                playerAttack.SetMeleeWeapon(weapon);
                playerAttack.EnableAttacks();
            }
            else { playerAttack.DisableAttacks(); }
        }
        else { playerAttack.DisableAttacks(); }
    }

    private void HandleItemUse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            int selectedSlot = inventorySystem.selectedSlot;
            GameObject selectedItem = inventorySystem.GetItemInSlot(selectedSlot);
            if (selectedSlot == 0 || selectedSlot == 1 || selectedSlot == 10) return;
            if (selectedSlot >= 2 && selectedItem != null)
            {
                Item item = selectedItem.GetComponent<Item>();
                if (item != null && (item.isMeleeWeapon || item.isRangedWeapon))
                    EquipWeaponFromSlot(selectedSlot, item);
                else if (item != null && item.isArmor)
                    EquipArmorFromSlot(selectedSlot, item);
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            int selectedSlot = inventorySystem.selectedSlot;
            GameObject selectedItem = inventorySystem.GetItemInSlot(selectedSlot);
            if (selectedSlot >= 2 && selectedItem != null)
            {
                Item item = selectedItem.GetComponent<Item>();
                if (item != null && (item.itemType == ItemType.Consumable || item.itemType == ItemType.Utility))
                {
                    item.Use(playerHealth, playerAttack, playerMovement);
                    if (item.itemType == ItemType.Consumable)
                        inventorySystem.RemoveSelectedItem();
                }
            }
        }
    }

    private void EquipWeaponFromSlot(int slotIndex, Item weaponItem)
    {
        int targetSlot = (weaponItem.itemType == ItemType.MeleeWeapon) ? 0 : 1;
        GameObject targetItemPrefab = inventorySystem.GetItemInSlot(targetSlot);
        int targetQuantity = inventorySystem.GetQuantityInSlot(targetSlot);
        inventorySystem.slots[targetSlot].itemPrefab = weaponItem.gameObject;
        inventorySystem.slots[targetSlot].quantity = 1;
        if (targetItemPrefab != null)
        {
            inventorySystem.slots[slotIndex].itemPrefab = targetItemPrefab;
            inventorySystem.slots[slotIndex].quantity = targetQuantity;
        }
        else
        {
            inventorySystem.slots[slotIndex].itemPrefab = null;
            inventorySystem.slots[slotIndex].quantity = 0;
        }
        inventorySystem.NotifyInventoryChanged();
        inventorySystem.SelectSlot(targetSlot);
        UpdateWeapon();
        if (playerAttack != null)
        {
            playerAttack.SetWeaponCrit(weaponItem.enableCritical, weaponItem.criticalChance, weaponItem.criticalDamageMultiplier, weaponItem.criticalDamageAdditive);
            playerAttack.SetWeaponOnHitEffects(weaponItem.enableOnHitEffects, weaponItem.onHitHealthRestore, weaponItem.onHitFoodRestore, weaponItem.applyPoisonOnHit, weaponItem.poisonDamagePerSecond, weaponItem.poisonDuration, weaponItem.applyColdOnHit, weaponItem.coldDuration);
        }
    }

    private void EquipArmorFromSlot(int slotIndex, Item armorItem)
    {
        int armorSlot = 10;
        GameObject oldArmor = inventorySystem.GetArmorItem();
        int oldQuantity = inventorySystem.GetArmorQuantity();
        inventorySystem.SetArmorItem(armorItem.gameObject, 1);
        if (oldArmor != null)
        {
            inventorySystem.slots[slotIndex].itemPrefab = oldArmor;
            inventorySystem.slots[slotIndex].quantity = oldQuantity;
        }
        else
        {
            inventorySystem.slots[slotIndex].itemPrefab = null;
            inventorySystem.slots[slotIndex].quantity = 0;
        }
        inventorySystem.NotifyInventoryChanged();
        UpdateArmorStats();
        UpdateArmorEffects(armorItem);
    }

    public void LoadArmorEffectsFromCurrentArmor()
    {
        if (playerAttack == null) return;
        GameObject armorItem = inventorySystem.GetArmorItem();
        if (armorItem != null)
        {
            Item armor = armorItem.GetComponent<Item>();
            if (armor != null && armor.isArmor) UpdateArmorEffects(armor);
            else ClearArmorEffects();
        }
        else ClearArmorEffects();
    }

    private void UpdateArmorEffects(Item armorItem)
    {
        if (playerAttack == null) return;
        playerAttack.SetArmorOnHitEffects(armorItem.enableArmorOnHitEffects, armorItem.armorOnHitHealthRestore, armorItem.armorOnHitFoodRestore, armorItem.armorApplyPoisonOnHit, armorItem.armorPoisonDamage, Mathf.RoundToInt(armorItem.armorPoisonDuration), armorItem.armorApplyColdOnHit, Mathf.RoundToInt(armorItem.armorColdDuration));
    }

    private void ClearArmorEffects()
    {
        if (playerAttack == null) return;
        playerAttack.SetArmorOnHitEffects(false, 0, 0, false, 0f, 0, false, 0);
    }

    public void ShowDropConfirmation(GameObject item, int slotIndex)
    {
        Debug.Log($"ShowDropConfirmation called for slot {slotIndex}, item: {(item != null ? item.name : "null")}");
        if (item == null)
        {
            Debug.Log("Item is null, cannot drop");
            return;
        }
        if (confirmDropPanel == null)
        {
            Debug.LogError("confirmDropPanel not assigned!");
            return;
        }
        pendingDropSlot = slotIndex;
        Item itemComp = item.GetComponent<Item>();
        string itemName = itemComp != null ? itemComp.GetLocalizedName() : item.name;
        InventoryLocalizedStrings loc = GetUILocalization();
        confirmDropText.text = $"{loc.confirmDropTitle} {itemName}?";
        confirmDropPanel.SetActive(true);
    }

    private void ConfirmDrop()
    {
        Debug.Log($"ConfirmDrop called, pendingDropSlot = {pendingDropSlot}");
        if (pendingDropSlot != -1)
        {
            inventorySystem.RemoveItemFromSlot(pendingDropSlot, 1);
            Debug.Log($"Item removed from slot {pendingDropSlot}");
            pendingDropSlot = -1;
        }
        if (confirmDropPanel != null) confirmDropPanel.SetActive(false);
        Debug.LogWarning("Кнопка сработала!");
    }

    private void CancelDrop()
    {
        pendingDropSlot = -1;
        if (confirmDropPanel != null) confirmDropPanel.SetActive(false);
    }

    public void ShowItemInfo(GameObject item, int slotIndex)
    {
        Debug.Log($"ShowItemInfo called for slot {slotIndex}, item: {(item != null ? item.name : "null")}");
        if (item == null)
        {
            Debug.Log("Item is null, cannot show info");
            return;
        }
        if (infoPanel == null)
        {
            Debug.LogError("infoPanel not assigned!");
            return;
        }
        Item itemComp = item.GetComponent<Item>();
        if (itemComp == null)
        {
            Debug.LogError("Item component not found on " + item.name);
            return;
        }

        InventoryLocalizedStrings loc = GetUILocalization();
        infoTitleText.text = itemComp.GetLocalizedName();
        string localizedDesc = itemComp.GetLocalizedDescription();
        string effectDesc = itemComp.GetEffectDescription();
        if (!string.IsNullOrEmpty(effectDesc))
            localizedDesc += "\n\n" + effectDesc;
        if (string.IsNullOrEmpty(localizedDesc))
            localizedDesc = loc.noDescription;
        infoDescriptionText.text = localizedDesc;
        infoPanel.SetActive(true);
    }

    public void UpdateArmorStats()
    {
        if (playerHealth == null) return;
        GameObject armorItem = inventorySystem.GetArmorItem();
        if (armorItem != null)
        {
            Item item = armorItem.GetComponent<Item>();
            if (item != null && item.isArmor) playerHealth.SetArmor(item.armorDefense);
            else playerHealth.SetArmor(0);
        }
        else playerHealth.SetArmor(0);
    }

    public bool AddItemToInventory(GameObject itemPrefab) => inventorySystem.GiveItem(itemPrefab);

    public void RemoveItem(GameObject itemPrefab)
    {
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject slotItem = inventorySystem.GetItemInSlot(i);
            if (slotItem != null && slotItem.name.Replace("(Clone)", "") == itemPrefab.name)
            {
                if (inventorySystem.GetQuantityInSlot(i) > 1) inventorySystem.slots[i].quantity--;
                else { inventorySystem.slots[i].itemPrefab = null; inventorySystem.slots[i].quantity = 0; }
                inventorySystem.NotifyInventoryChanged();
                if (i == 10) { UpdateArmorStats(); LoadArmorEffectsFromCurrentArmor(); }
                return;
            }
        }
    }
}