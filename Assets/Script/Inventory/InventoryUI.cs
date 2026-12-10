using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform slotsParent;
    public InventorySlotUI[] slotUIs;

    private InventorySystem inventorySystem;
    private InventoryManager manager;

    public void Initialize(InventorySystem invSystem)
    {
        inventorySystem = invSystem;
        manager = FindObjectOfType<InventoryManager>();
        if (manager == null)
            Debug.LogError("InventoryManager not found in InventoryUI.Initialize!");

        if (slotUIs == null || slotUIs.Length == 0)
        {
            CreateSlots();
        }
        inventorySystem.OnInventoryChanged += UpdateAllSlots;
        UpdateAllSlots();
    }

    private void CreateSlots()
    {
        foreach (Transform child in slotsParent)
        {
            Destroy(child.gameObject);
        }

        slotUIs = new InventorySlotUI[inventorySystem.slots.Length];
        for (int i = 0; i < inventorySystem.slots.Length; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, slotsParent);
            InventorySlotUI slotUI = slotGO.GetComponent<InventorySlotUI>();
            slotUI.Initialize(inventorySystem, manager, i);
            slotUIs[i] = slotUI;
        }
    }

    private void UpdateAllSlots()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] != null)
            {
                GameObject item = inventorySystem.GetItemInSlot(i);
                int quantity = inventorySystem.GetQuantityInSlot(i);
                slotUIs[i].UpdateSlot(item, quantity);
                slotUIs[i].SetSelected(i == inventorySystem.selectedSlot);
            }
        }
    }

    private void OnDestroy()
    {
        if (inventorySystem != null)
            inventorySystem.OnInventoryChanged -= UpdateAllSlots;
    }
}