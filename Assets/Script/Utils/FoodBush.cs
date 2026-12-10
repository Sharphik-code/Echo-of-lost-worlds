using UnityEngine;
using UnityEngine.UI;

public class FoodBush : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int foodAmount = 1;
    [SerializeField] private float respawnTime = 60f;
    [SerializeField] private float interactDistance = 1f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("References")]
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private GameObject bushVisual;
    [SerializeField] private ParticleSystem collectParticles;
    [SerializeField] private GameObject interactHint;
    [SerializeField] private Text interactHintText;

    private Collider2D bushCollider;
    private bool isCollected = false;
    private Transform playerTransform;
    private bool playerInRange = false;

    private void Awake()
    {
        bushCollider = GetComponent<Collider2D>();

        if (healthSystem == null)
        {
            healthSystem = FindObjectOfType<HealthSystem>();
        }

        if (interactHint != null)
        {
            interactHint.SetActive(false);
        }

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (isCollected) return;

        // Проверяем расстояние до игрока
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        bool nowInRange = distance <= interactDistance;

        // Если состояние "в зоне" изменилось
        if (nowInRange != playerInRange)
        {
            playerInRange = nowInRange;
            UpdateHintVisibility();
        }

        // Если игрок в зоне и нажал кнопку
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            CollectBush();
        }
    }

    private void UpdateHintVisibility()
    {
        if (interactHint == null) return;

        interactHint.SetActive(playerInRange && !isCollected);

        if (interactHintText != null)
        {
            interactHintText.text = $"{interactKey} - Собрать ягоды";
        }
    }

    private void CollectBush()
    {
        isCollected = true;
        playerInRange = false;
        UpdateHintVisibility();

        // Добавляем еду игроку
        if (healthSystem != null)
        {
            healthSystem.AddFood(foodAmount);
        }

        // Эффекты
        if (collectParticles != null)
        {
            collectParticles.Play();
        }

        // Отключаем визуал и коллайдер
        bushVisual.SetActive(false);
        bushCollider.enabled = false;

        // Возрождение
        Invoke("RespawnBush", respawnTime);
    }

    private void RespawnBush()
    {
        isCollected = false;
        bushVisual.SetActive(true);
        bushCollider.enabled = true;
    }

    // Визуализация радиуса взаимодействия в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}