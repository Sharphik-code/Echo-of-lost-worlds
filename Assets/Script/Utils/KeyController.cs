using UnityEngine;

public class KeyController : MonoBehaviour
{
    [Header("��������� ���������")]
    public float levitationHeight = 0.5f;
    public float levitationSpeed = 1f;

    [Header("��������� ��������")]
    public GameObject keyPrefab; // ������ ����� ��� ���������
    public string playerTag = "Player";

    private Vector3 startPosition;
    private bool isCollected = false;

    public InventoryManager inventoryManager;
    //public InventorySystem inventorySystem;

    void Start()
    {
        startPosition = transform.position;

        // �������� ������������ �������
        if (keyPrefab == null)
        {
            Debug.LogError("�� �������� ������ �����!", this);
        }
    }

    void Update()
    {
        if (!isCollected)
        {
            // ���������
            float newY = startPosition.y + Mathf.Sin(Time.time * levitationSpeed) * levitationHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag(playerTag) && !isCollected)
    {
        isCollected = true;

        // Получаем InventorySystem вместо InventoryManager
        InventorySystem inventorySystem = FindObjectOfType<InventorySystem>();
        
        if (inventorySystem != null && keyPrefab != null)
        {
            // Используем GiveItem вместо AddItemToInventory
            if (inventorySystem.GiveItem(keyPrefab))
            {
                Debug.Log("Предмет добавлен в инвентарь!");
            }
            else
            {
                Debug.LogWarning("Не удалось добавить предмет в инвентарь!");
                // Возвращаем состояние, если не удалось добавить
                isCollected = false;
                return;
            }
        }
        else
        {
            Debug.LogWarning("InventorySystem не найден или предмет не установлен!");
            isCollected = false;
            return;
        }
        
        Destroy(gameObject);
    }
}
}