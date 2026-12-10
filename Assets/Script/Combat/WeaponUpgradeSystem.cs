using UnityEngine;
using System.Collections.Generic;

public class WeaponUpgradeSystem : MonoBehaviour
{
    [System.Serializable]
    public class WeaponUpgradePath
    {
        public string pathName;
        public List<GameObject> weaponPrefabs; // ������ � ������� ���������
        public int currentLevel = 0;
    }

    [Header("���������")]
    public KeyCode interactKey = KeyCode.E;
    public float interactRange = 2f;
    public LayerMask workbenchLayer;

    [Header("���� ���������")]
    public WeaponUpgradePath swordPath;
    public WeaponUpgradePath bowPath;

    [Header("UI References")]
    public GameObject upgradePanel;
    public Transform buttonsParent;
    public GameObject upgradeButtonPrefab;

    private InventorySystem inventory;
    private bool isNearWorkbench = false;
    private int upgradePoints = 0;

    private void Start()
    {
        inventory = FindObjectOfType<InventorySystem>();
        upgradePanel.SetActive(false);
    }

    private void Update()
    {
        CheckWorkbenchProximity();

        if (isNearWorkbench && Input.GetKeyDown(interactKey))
        {
            ToggleUpgradeMenu();
        }
    }

    private void CheckWorkbenchProximity()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRange, workbenchLayer);
        isNearWorkbench = hit != null;
    }

    private void ToggleUpgradeMenu()
    {
        if (upgradePanel.activeSelf)
        {
            upgradePanel.SetActive(false);
            Time.timeScale = 1f; // равццйр
        }
        else
        {
            upgradePanel.SetActive(true);
            Time.timeScale = 0f; // ����� ����
            UpdateUpgradeUI();
        }
    }

    private void UpdateUpgradeUI()
    {
        // ������� ������ ������
        foreach (Transform child in buttonsParent)
        {
            Destroy(child.gameObject);
        }

        // ������� ������ ��� �����
        for (int i = swordPath.currentLevel + 1; i < swordPath.weaponPrefabs.Count; i++)
        {
            if (i == swordPath.currentLevel + 1) // ���������� ������ ��������� �������
            {
                CreateUpgradeButton(swordPath, i);
                break;
            }
        }

        // ������� ������ ��� �����
        for (int i = bowPath.currentLevel + 1; i < bowPath.weaponPrefabs.Count; i++)
        {
            if (i == bowPath.currentLevel + 1) // ���������� ������ ��������� �������
            {
                CreateUpgradeButton(bowPath, i);
                break;
            }
        }
    }

    private void CreateUpgradeButton(WeaponUpgradePath path, int level)
    {
        GameObject buttonObj = Instantiate(upgradeButtonPrefab, buttonsParent);
        UpgradeButton button = buttonObj.GetComponent<UpgradeButton>();

        Item weaponItem = path.weaponPrefabs[level].GetComponent<Item>();

        button.Setup(
            weaponItem.itemName,
            weaponItem.icon,
            level.ToString(),
            () => TryUpgradeWeapon(path, level)
        );
    }

    public void TryUpgradeWeapon(WeaponUpgradePath path, int targetLevel)
    {
        if (upgradePoints <= 0)
        {
            Debug.Log("������������ ����� ���������!");
            return;
        }

        if (targetLevel != path.currentLevel + 1)
        {
            Debug.Log("������� ����� �������� ���������� �������!");
            return;
        }

        // �������� ������
        path.currentLevel = targetLevel;
        GameObject newWeapon = path.weaponPrefabs[targetLevel];

        // �������� ������ � ���������
        if (path == swordPath)
        {
            inventory.slots[0].itemPrefab = newWeapon;
        }
        else if (path == bowPath)
        {
            inventory.slots[1].itemPrefab = newWeapon;
        }

        upgradePoints--;
        inventory.NotifyInventoryChanged();
        UpdateUpgradeUI();
    }

    public void AddUpgradePoint()
    {
        upgradePoints++;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}