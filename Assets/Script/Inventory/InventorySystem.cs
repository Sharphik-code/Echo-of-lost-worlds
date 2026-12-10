using UnityEngine;
using System;
using System.Collections.Generic;

public enum ItemType { MeleeWeapon, RangedWeapon, Consumable, Utility, Armor }

[Serializable]
public class InventorySlot
{
    public GameObject itemPrefab;
    public int quantity;
}

public class InventorySystem : MonoBehaviour
{
    public InventorySlot[] slots = new InventorySlot[11];
    public int selectedSlot = 0;

    public delegate void InventoryChanged();
    public event InventoryChanged OnInventoryChanged;

    private const string ITEM_PREFIX = "item_";
    private const string QUANTITY_PREFIX = "qty_";
    private const string SELECTED_SLOT_KEY = "selected_slot";

    [Header("База предметов (можно заполнять вручную)")]
    public List<GameObject> itemPrefabs = new List<GameObject>();

    private Dictionary<string, GameObject> prefabDictionary = new Dictionary<string, GameObject>();
    private bool dictionaryBuilt = false;

    public AudioSource audioSource;

    private void Awake()
    {
        InitializeSlots();
        BuildPrefabDictionary();
    }

    private void InitializeSlots()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot
            {
                itemPrefab = null,
                quantity = 0
            };
        }
    }

    private void BuildPrefabDictionary()
    {
        if (dictionaryBuilt) return;
        prefabDictionary.Clear();

        if (itemPrefabs != null)
        {
            foreach (var prefab in itemPrefabs)
            {
                if (prefab != null)
                {
                    string cleanName = prefab.name.Replace("(Clone)", "");
                    if (!prefabDictionary.ContainsKey(cleanName))
                        prefabDictionary[cleanName] = prefab;
                }
            }
        }

        Item[] allItems = Resources.LoadAll<Item>("Items");
        foreach (Item item in allItems)
        {
            if (item != null)
            {
                GameObject prefab = item.gameObject;
                string cleanName = prefab.name.Replace("(Clone)", "");
                if (!prefabDictionary.ContainsKey(cleanName))
                {
                    prefabDictionary[cleanName] = prefab;
                    if (!itemPrefabs.Contains(prefab))
                        itemPrefabs.Add(prefab);
                }
            }
        }

        dictionaryBuilt = true;
    }

    public void RefreshItemDatabase()
    {
        dictionaryBuilt = false;
        BuildPrefabDictionary();
    }

    public GameObject GetPrefabByName(string prefabName)
    {
        if (!dictionaryBuilt) BuildPrefabDictionary();
        string cleanName = prefabName.Replace("(Clone)", "");
        if (prefabDictionary.TryGetValue(cleanName, out GameObject prefab))
            return prefab;
        return null;
    }

    public void LoadInventory(int slot = -1)
    {
        if (slot == -1) slot = SaveManager.CurrentSlot;
        string slotSuffix = $"_{slot}";

        selectedSlot = PlayerPrefs.GetInt(SELECTED_SLOT_KEY + slotSuffix, 0);

        for (int i = 0; i < slots.Length; i++)
        {
            string itemKey = $"{ITEM_PREFIX}{i}{slotSuffix}";
            string quantityKey = $"{QUANTITY_PREFIX}{i}{slotSuffix}";

            if (PlayerPrefs.HasKey(itemKey))
            {
                string prefabName = PlayerPrefs.GetString(itemKey);
                slots[i].quantity = PlayerPrefs.GetInt(quantityKey, 1);
                slots[i].itemPrefab = GetPrefabByName(prefabName);

                if (slots[i].itemPrefab == null || slots[i].quantity <= 0)
                {
                    slots[i].itemPrefab = null;
                    slots[i].quantity = 0;
                }
            }
            else
            {
                slots[i].itemPrefab = null;
                slots[i].quantity = 0;
            }
        }
        NotifyInventoryChanged();
        FindObjectOfType<InventoryManager>()?.UpdateWeapon();
        FindObjectOfType<InventoryManager>()?.UpdateArmorStats();
        
        InventoryManager invManager = FindObjectOfType<InventoryManager>();
        if (invManager != null)
        {
            invManager.LoadArmorEffectsFromCurrentArmor();
        }
    }

    public void SaveInventory(int slot = -1)
    {
        if (slot == -1) slot = SaveManager.CurrentSlot;
        string slotSuffix = $"_{slot}";

        for (int i = 0; i < slots.Length; i++)
        {
            string itemKey = $"{ITEM_PREFIX}{i}{slotSuffix}";
            string quantityKey = $"{QUANTITY_PREFIX}{i}{slotSuffix}";

            if (slots[i].itemPrefab != null)
            {
                PlayerPrefs.SetString(itemKey, slots[i].itemPrefab.name);
                PlayerPrefs.SetInt(quantityKey, slots[i].quantity);
            }
            else
            {
                PlayerPrefs.DeleteKey(itemKey);
                PlayerPrefs.DeleteKey(quantityKey);
            }
        }

        PlayerPrefs.SetInt(SELECTED_SLOT_KEY + slotSuffix, selectedSlot);
        PlayerPrefs.Save();
    }

    public bool GiveItem(GameObject itemPrefab)
    {
        if (itemPrefab == null) return false;
        Item itemComponent = itemPrefab.GetComponent<Item>();
        if (itemComponent == null) return false;

        if (itemComponent.isStackable)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].itemPrefab != null &&
                    slots[i].itemPrefab.name == itemPrefab.name &&
                    slots[i].quantity < itemComponent.maxStack)
                {
                    slots[i].quantity++;
                    NotifyInventoryChanged();
                    return true;
                }
            }
        }

        for (int i = 2; i < slots.Length; i++)
        {
            if (slots[i].itemPrefab == null)
            {
                slots[i].itemPrefab = itemPrefab;
                slots[i].quantity = 1;
                NotifyInventoryChanged();
                return true;
            }
        }
        return false;
    }

    public bool TryAddItem(GameObject itemPrefab, bool forceReplaceWeapons = true)
    {
        return GiveItem(itemPrefab);
    }

    public bool ReplaceItemInSlot(int slotIndex, GameObject newItemPrefab, int quantity = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length) return false;
        slots[slotIndex].itemPrefab = newItemPrefab;
        slots[slotIndex].quantity = quantity;
        NotifyInventoryChanged();
        return true;
    }

    public int FindSlotWithItem(GameObject itemPrefab)
    {
        if (itemPrefab == null) return -1;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].itemPrefab != null && slots[i].itemPrefab.name == itemPrefab.name)
                return i;
        }
        return -1;
    }

    public void RemoveSelectedItem()
    {
        RemoveItemFromSlot(selectedSlot, 1);
    }

    public void RemoveItemFromSlot(int slotIndex, int amount = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length) return;
        if (slots[slotIndex].quantity > amount)
        {
            slots[slotIndex].quantity -= amount;
        }
        else
        {
            slots[slotIndex].itemPrefab = null;
            slots[slotIndex].quantity = 0;
        }
        NotifyInventoryChanged();
    }

    public void SelectSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length && slotIndex != 10)
        {
            selectedSlot = slotIndex;
            NotifyInventoryChanged();
        }
        if (audioSource != null)
	    audioSource.Play();
    }

    public void NotifyInventoryChanged()
    {
        OnInventoryChanged?.Invoke();
    }

    public GameObject GetItemInSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
            return slots[slotIndex].itemPrefab;
        return null;
    }

    public int GetQuantityInSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
            return slots[slotIndex].quantity;
        return 0;
    }

    public void ClearInventory()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].itemPrefab = null;
            slots[i].quantity = 0;
        }
        selectedSlot = 0;
        NotifyInventoryChanged();
    }

    public GameObject GetArmorItem()
    {
        return slots[10].itemPrefab;
    }

    public int GetArmorQuantity()
    {
        return slots[10].quantity;
    }

    public void SetArmorItem(GameObject itemPrefab, int quantity = 1)
    {
        slots[10].itemPrefab = itemPrefab;
        slots[10].quantity = quantity;
        NotifyInventoryChanged();
    }
}