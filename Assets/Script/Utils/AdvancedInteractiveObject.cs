using UnityEngine;
using UnityEngine.Events;

public class AdvancedInteractiveObject : MonoBehaviour
{
    [Header("Настройки")]
    public float interactionDistance = 3f;
    public KeyCode interactionKey = KeyCode.E;
    public GameObject hintObject;

    [Header("События")]
    public UnityEvent onInteract; // Событие при взаимодействии

    [Header("Эффекты")]
    public bool flipSpriteOnInteract = true;
    public GameObject objectToDeactivate;

    [Header("Звуки")]
    public AudioClip[] interactionSounds; // Массив звуков для взаимодействия
    public AudioSource audioSource; // Источник звука

    private Transform player;
    private bool isPlayerNear = false;
    private SpriteRenderer spriteRenderer;

    public string TagPlayer = "Player";

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (hintObject != null)
            hintObject.SetActive(false);

        // Инициализация AudioSource
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (player == null) Debug.Log("Игрок не найден");

        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        isPlayerNear = distance <= interactionDistance;

        if (hintObject != null)
            hintObject.SetActive(isPlayerNear);

        if (isPlayerNear && Input.GetKeyDown(interactionKey))
        {
            PerformInteraction();
        }
    }

    void PerformInteraction()
    {
        // Воспроизводим случайный звук взаимодействия
        PlayRandomInteractionSound();

        // Отражаем спрайт
        if (flipSpriteOnInteract && spriteRenderer != null)
        {
            spriteRenderer.flipY = !spriteRenderer.flipY;
        }

        // Деактивируем объект
        if (objectToDeactivate != null)
        {
            objectToDeactivate.SetActive(false);
        }

        // Вызываем событие
        onInteract.Invoke();
    }

    void PlayRandomInteractionSound()
    {
        if (interactionSounds != null && interactionSounds.Length > 0 && audioSource != null)
        {
            int randomIndex = Random.Range(0, interactionSounds.Length);
            audioSource.PlayOneShot(interactionSounds[randomIndex]);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}