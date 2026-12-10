using UnityEngine;

public class InventoryStarter : MonoBehaviour
{
    [Header("��������� ������")]
    public GameObject starterSwordPrefab;
    public GameObject starterBowPrefab;
    public GameObject Obj1;
    public GameObject Obj2;

    private void Start()
    {
        InventoryManager inventoryManager = GetComponent<InventoryManager>();
        //GiveStartingWeapons();
        inventoryManager.UpdateWeapon();
    }

    public void GiveStartingWeapons()
    {
        InventoryManager inventoryManager = GetComponent<InventoryManager>();
        if (inventoryManager == null) return;

        if (starterSwordPrefab != null)
        {
            inventoryManager.AddItemToInventory(starterSwordPrefab);
        }
        if (starterBowPrefab != null)
        {
            inventoryManager.AddItemToInventory(starterBowPrefab);
        }

        inventoryManager.inventorySystem.SelectSlot(0);
        inventoryManager.UpdateWeapon();
    }
    public void GiveObj1()
    {
        InventoryManager inventoryManager = GetComponent<InventoryManager>();
        if (inventoryManager == null) return;

        if (Obj1 != null)
        {
            inventoryManager.AddItemToInventory(Obj1);
        }
        

        inventoryManager.inventorySystem.SelectSlot(0);
        inventoryManager.UpdateWeapon();
    }
    public void GiveObj2()
    {
        InventoryManager inventoryManager = GetComponent<InventoryManager>();
        if (inventoryManager == null) return;

        if (Obj2 != null)
        {
            inventoryManager.AddItemToInventory(Obj2);
        }


        inventoryManager.inventorySystem.SelectSlot(0);
        inventoryManager.UpdateWeapon();
    }
}