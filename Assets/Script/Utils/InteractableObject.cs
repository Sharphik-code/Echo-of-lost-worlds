using UnityEngine;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject itemPrefab;
    public float interactionDistance = 2f;
    public KeyCode interactionKey = KeyCode.E;
    public LayerMask playerLayerMask = 1;

    [Header("Ручное назначение игрока")]
    public GameObject playerObj;

    [Header("Подсказка")]
    public GameObject hintUI;
    public Text hintText;

    [Header("Карта")]
    public bool IsMap = false;
    public GameObject MAP;

    [Header("Режим работы")]
    [Tooltip("Включено - старая проверка расстояния (без учёта триггеров). Выключено - новый режим через триггеры с подсчётом коллайдеров.")]
    public bool useLegacyDistanceCheck = false;

    private Transform playerTransform;
    private bool isPlayerNear = false;
    
    // Для нового режима
    private int playerCollidersInside = 0;

    private void Start()
    {
        FindPlayer();
        if (hintUI != null) hintUI.SetActive(false);
    }

    private void FindPlayer()
    {
        GameObject player = null;
        if (playerObj != null)
            player = playerObj;
        else
            player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && ((1 << player.layer) & playerLayerMask) != 0)
        {
            playerTransform = player.transform;
            Debug.Log("Игрок найден (скрипт подбора предметов)");
        }
        else
            Debug.LogWarning("Игрок не найден или не на нужном слое.");
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // Старый режим: только расстояние, триггеры игнорируются
        if (useLegacyDistanceCheck)
        {
            float distance = Vector3.Distance(transform.position, playerTransform.position);
            bool nowNear = distance <= interactionDistance;

            if (nowNear && !isPlayerNear)
                OnPlayerEnter();
            else if (!nowNear && isPlayerNear)
                OnPlayerExit();
        }

        // Взаимодействие по клавише (работает в обоих режимах)
        if (isPlayerNear && Input.GetKeyDown(interactionKey))
            OnInteract();
    }

    // 2D и 3D триггеры — работают только в новом режиме
    private void OnTriggerEnter2D(Collider2D other) => HandleTriggerEnter(other.gameObject);
    private void OnTriggerExit2D(Collider2D other) => HandleTriggerExit(other.gameObject);
    private void OnTriggerEnter(Collider other) => HandleTriggerEnter(other.gameObject);
    private void OnTriggerExit(Collider other) => HandleTriggerExit(other.gameObject);

    private void HandleTriggerEnter(GameObject other)
    {
        if (useLegacyDistanceCheck) return;   // в старом режиме триггеры не участвуют
        if (!IsPlayerObject(other)) return;

        playerCollidersInside++;
        if (playerCollidersInside == 1)
            OnPlayerEnter();
    }

    private void HandleTriggerExit(GameObject other)
    {
        if (useLegacyDistanceCheck) return;
        if (!IsPlayerObject(other)) return;

        playerCollidersInside--;
        if (playerCollidersInside == 0)
            OnPlayerExit();
    }

    private bool IsPlayerObject(GameObject obj)
    {
        bool isPlayer = obj.CompareTag("Player") || (playerObj != null && obj == playerObj);
        if (!isPlayer) return false;
        return ((1 << obj.layer) & playerLayerMask) != 0;
    }

    private void OnPlayerEnter()
    {
        isPlayerNear = true;
        if (hintUI != null)
        {
            hintUI.SetActive(true);
            if (hintText != null)
                hintText.text = $"{interactionKey} — взять";
        }
        Debug.Log("Игрок может взять предмет");
    }

    private void OnPlayerExit()
    {
        isPlayerNear = false;
        if (hintUI != null) hintUI.SetActive(false);
        Debug.Log("Игрок не может взять предмет");
    }

    private void OnInteract()
    {
        Debug.Log("Взаимодействие");

        if (IsMap && MAP != null)
        {
            MAP.SetActive(true);
            return;
        }

        InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
        if (inventoryManager != null && itemPrefab != null)
        {
            if (inventoryManager.AddItemToInventory(itemPrefab))
            {
                Debug.Log($"Предмет {itemPrefab.name} добавлен в инвентарь");
                gameObject.SetActive(false);
                if (hintUI != null) hintUI.SetActive(false);
            }
            else
            {
                Debug.Log("Инвентарь полон");
            }
        }
        else
        {
            Debug.LogError("Нет InventoryManager или itemPrefab");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}