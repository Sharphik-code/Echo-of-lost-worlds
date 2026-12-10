using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private bool isGrounded;
    private Rigidbody2D rb;

    [Header("Interaction")]
    public float interactRange = 1f;
    public LayerMask interactableLayer;
    public Transform interactPoint;
    private Animator animator;

    [Header("Tools")]
    public Tool currentTool;  
    private bool isCarryingBeam = false;  
    private GameObject carriedBeam;  

    [Header("Resources")]
    public int wood = 0;
    public int stone = 0;
    public int ironOre = 0;
    public int fiber = 0;
    public int ironBars = 0;

    [Header("Crafting - Prefab References")]
    public GameObject axePrefab;
    public GameObject pickaxePrefab;
    public GameObject bowUpPrefab;
    // Добавь другие префабы по необходимости

    private InventoryManager inventoryManager;
    public ResourceManager RM;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        inventoryManager = FindObjectOfType<InventoryManager>();
        
        if (inventoryManager == null)
        {
            Debug.LogWarning("InventoryManager не найден на сцене!");
        }
    }

    public void Update()
    {
        HandleMovement();
        HandleJump();
        HandleInteraction();
    }

    public void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            //rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(interactPoint.position, interactRange, interactableLayer);

            foreach (Collider2D hit in hits)
            {
                ResourceNode resource = hit.GetComponent<ResourceNode>();
                if (resource != null && currentTool != null && currentTool.CanMine(resource.resourceType))
                {
                    animator.SetTrigger("Mine");
                    resource.Mine();
                    currentTool.Use();
                    break;
                }
            
                SupportBeam beam = hit.GetComponent<SupportBeam>();
                if (beam != null && !isCarryingBeam)
                {
                    carriedBeam = beam.PickUp();
                    isCarryingBeam = true;
                    break;
                }

                BeamSocket socket = hit.GetComponent<BeamSocket>();
                if (socket != null && isCarryingBeam)
                {
                    socket.PlaceBeam(carriedBeam);
                    isCarryingBeam = false;
                    carriedBeam = null;
                    break;
                }
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // Функция для добавления ресурсов (вызывается из ResourceNode)
    public void AddResource(string type, int amount)
    {
        switch (type)
        {
            case "Wood": RM.wood += amount; break;
            case "Stone": RM.stone += amount; break;
            case "IronOre": RM.ore += amount; break;
            case "Fiber": fiber += amount; break;
        }
        Debug.Log($"Получено: {amount} {type}. Всего: {type} = {GetResourceCount(type)}");
    }

    public int GetResourceCount(string type)
    {
        return type switch
        {
            "Wood" => RM.wood,
            "Stone" => RM.stone,
            "IronOre" => RM.ore,
            "Fiber" => fiber,
            "IronBar" => ironBars,
            _ => 0
        };
    }

    // Основная функция крафта - предмет добавляется в инвентарь
    public bool CraftItem(GameObject itemPrefab, string costType, int costAmount)
    {
        // Проверяем достаточно ли ресурсов
        if (GetResourceCount(costType) >= costAmount)
        {
            // Проверяем наличие InventoryManager
            if (inventoryManager == null)
            {
                inventoryManager = FindObjectOfType<InventoryManager>();
                if (inventoryManager == null)
                {
                    Debug.LogWarning("InventoryManager не найден!");
                    return false;
                }
            }

            // Пытаемся добавить предмет в инвентарь
            bool itemAdded = inventoryManager.AddItemToInventory(itemPrefab);
            
            if (itemAdded)
            {
                // Вычитаем стоимость
                DeductResource(costType, costAmount);
                
                Debug.Log($"Предмет создан и добавлен в инвентарь: {itemPrefab.name}. Потрачено: {costAmount} {costType}");
                return true;
            }
            else
            {
                Debug.Log("Инвентарь полон! Нельзя создать предмет.");
                return false;
            }
        }
        else
        {
            Debug.Log($"Недостаточно ресурсов! Нужно: {costAmount} {costType}, есть: {GetResourceCount(costType)}");
            return false;
        }
    }

    // Вспомогательная функция для вычитания ресурсов
    private void DeductResource(string type, int amount)
    {
        switch (type)
        {
            case "Wood": wood -= amount; break;
            case "Stone": stone -= amount; break;
            case "IronOre": ironOre -= amount; break;
            case "Fiber": fiber -= amount; break;
            case "IronBar": ironBars -= amount; break;
        }
    }

    // Готовые методы крафта для UI кнопок
    public void CraftAxe()
    {
        if (axePrefab != null)
        {
            CraftItem(axePrefab, "Wood", 5); // Топор за 5 дерева
        }
        else
        {
            Debug.LogWarning("Axe prefab не назначен в инспекторе!");
        }
    }

    public void CraftPickaxe()
    {
        if (pickaxePrefab != null)
        {
            CraftItem(pickaxePrefab, "Stone", 3); // Кирка за 3 камня
        }
        else
        {
            Debug.LogWarning("Pickaxe prefab не назначен в инспекторе!");
        }
    }

    public void CraftBowUp()
    {
        if (bowUpPrefab != null)
        {
            CraftItem(bowUpPrefab, "Wood", 5); // Лук за 5 дерева
            Debug.Log("Попытка создания BowUp");
        }
        else
        {
            Debug.LogWarning("BowUp prefab не назначен в инспекторе!");
        }
    }

    // Универсальный метод для UI кнопок
    public void CraftItemByParameters(GameObject itemPrefab, string costType, int costAmount)
    {
        CraftItem(itemPrefab, costType, costAmount);
    }

    // Метод для крафта по имени предмета (альтернативный вариант)
    public void CraftItemByName(string itemName)
    {
        switch (itemName)
        {
            case "Axe":
                CraftAxe();
                break;
            case "Pickaxe":
                CraftPickaxe();
                break;
            case "BowUp":
                CraftBowUp();
                break;
            default:
                Debug.LogWarning($"Неизвестный предмет для крафта: {itemName}");
                break;
        }
    }
}