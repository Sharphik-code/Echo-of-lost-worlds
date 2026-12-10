using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class InteractiveObjectUniv : MonoBehaviour
{
    [Header("Настройки дистанции")]
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private bool showDebugRadius = true;
    
    [Header("Настройки подсказки")]
    [SerializeField] private GameObject hintPrefab;
    [SerializeField] private Vector2 hintOffset = new Vector2(0, 1f);
    private GameObject currentHint;
    
    [Header("События")]
    [SerializeField] private UnityEvent onInteract;
    
    [Header("Телепортация")]
    [SerializeField] private Transform teleportTarget;
    [SerializeField] private bool teleportPlayerOnInteract = false;
    
    [Header("Активация объектов")]
    [SerializeField] private GameObject[] objectsToActivate;
    [SerializeField] private GameObject[] objectsToDeactivate;
    
    private bool isPlayerInRange = false;
    
    void Update()
    {
        CheckPlayerDistance();
        
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            OnInteract();
        }
    }
    
    void CheckPlayerDistance()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        
        float distance = Vector2.Distance(transform.position, player.transform.position);
        bool wasInRange = isPlayerInRange;
        isPlayerInRange = distance <= interactionDistance;
        
        if (isPlayerInRange && !wasInRange)
        {
            ShowHint();
        }
        else if (!isPlayerInRange && wasInRange)
        {
            HideHint();
        }
    }
    
    void ShowHint()
    {
        if (hintPrefab != null && currentHint == null)
        {
            Vector3 hintPosition = transform.position + (Vector3)hintOffset;
            currentHint = Instantiate(hintPrefab, hintPosition, Quaternion.identity);
            currentHint.transform.SetParent(transform);
        }
    }
    
    void HideHint()
    {
        if (currentHint != null)
        {
            Destroy(currentHint);
            currentHint = null;
        }
    }
    
    void OnInteract()
    {
        Debug.Log("Взаимодействие с объектом: " + gameObject.name);
        
        // Вызываем пользовательские события
        onInteract.Invoke();
        
        // Дополнительные функции
        if (teleportPlayerOnInteract && teleportTarget != null)
        {
            TeleportPlayer();
        }
        
        HandleObjectActivation();
    }
    
    void TeleportPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && teleportTarget != null)
        {
            player.transform.position = teleportTarget.position;
            Debug.Log("Игрок телепортирован к: " + teleportTarget.name);
        }
    }
    
    void HandleObjectActivation()
    {
        // Активируем объекты
        foreach (GameObject obj in objectsToActivate)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                Debug.Log("Активирован объект: " + obj.name);
            }
        }
        
        // Деактивируем объекты
        foreach (GameObject obj in objectsToDeactivate)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                Debug.Log("Деактивирован объект: " + obj.name);
            }
        }
    }
    
    // Визуализация радиуса взаимодействия в редакторе
    void OnDrawGizmosSelected()
    {
        if (showDebugRadius)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);
            
            // Показываем смещение подсказки
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)hintOffset);
            Gizmos.DrawWireSphere(transform.position + (Vector3)hintOffset, 0.1f);
        }
        
        // Показываем цель телепортации
        if (teleportTarget != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, teleportTarget.position);
            Gizmos.DrawWireSphere(teleportTarget.position, 0.3f);
        }
    }
    
    // Методы для внешнего доступа
    public void SetInteractionDistance(float newDistance)
    {
        interactionDistance = newDistance;
    }
    
    public void ForceShowHint()
    {
        ShowHint();
    }
    
    public void ForceHideHint()
    {
        HideHint();
    }
    
    public void CustomTeleport(Transform target)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && target != null)
        {
            player.transform.position = target.position;
        }
    }
    
    // Новый метод для установки цели телепортации
    public void SetTeleportTarget(Transform newTarget)
    {
        teleportTarget = newTarget;
    }
}