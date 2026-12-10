using UnityEngine;
using UnityEngine.Events;

public class AdvancedInteractiveObject2 : MonoBehaviour
{
    [Header("Настройки")]
    public float interactionDistance = 3f;
    public KeyCode interactionKey = KeyCode.E;
    public GameObject hintObject;

    [Header("События")]
    public UnityEvent onInteract;

    [Header("Эффекты")]
    public bool flipSpriteOnInteract = true;
    public GameObject objectToDeactivate;

    [Header("Звуки")]
    public AudioClip[] interactionSounds;
    public AudioSource audioSource;

    [Header("Режим работы")]
    [Tooltip("Включено - старая проверка расстояния (без триггеров). Выключено - новый режим через триггеры с подсчётом коллайдеров.")]
    public bool useLegacyDistanceCheck = true;

    [Header("Игрок")]
    [Tooltip("Перетащите сюда объект игрока, если он может быть деактивирован или нужен конкретный объект. Если оставить пустым — поиск по тегу.")]
    public GameObject manualPlayer;
    public string playerTag = "Player";

    private Transform player;
    private bool isPlayerNear = false;
    private SpriteRenderer spriteRenderer;

    // Для нового режима с триггерами
    private int playerCollidersInside = 0;

    void Start()
    {
        Debug.Log($"[{gameObject.name}] Start. Режим: {(useLegacyDistanceCheck ? "Legacy (расстояние)" : "Trigger (коллайдеры)")}");

        // Поиск игрока: сначала ручная ссылка, потом тег
        if (manualPlayer != null)
        {
            player = manualPlayer.transform;
            Debug.Log($"[{gameObject.name}] Игрок назначен вручную: {manualPlayer.name}");
        }
        else
        {
            GameObject found = GameObject.FindGameObjectWithTag(playerTag);
            if (found != null)
            {
                player = found.transform;
                Debug.Log($"[{gameObject.name}] Игрок найден по тегу '{playerTag}': {found.name}");
            }
            else
            {
                Debug.LogError($"[{gameObject.name}] Игрок с тегом '{playerTag}' не найден! Назначьте его вручную.");
            }
        }

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (hintObject != null)
        {
            hintObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Hint изначально выключен");
        }

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (player == null)
        {
            // Можно залогировать один раз, но чтобы не спамить, пропускаем
            return;
        }

        // Старый режим: только расстояние, триггеры игнорируются
        if (useLegacyDistanceCheck)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            bool nowNear = distance <= interactionDistance;

            if (nowNear && !isPlayerNear)
            {
                Debug.Log($"[{gameObject.name}] Legacy: игрок вошёл в зону (дистанция {distance:F2})");
                OnPlayerEnter();
            }
            else if (!nowNear && isPlayerNear)
            {
                Debug.Log($"[{gameObject.name}] Legacy: игрок покинул зону (дистанция {distance:F2})");
                OnPlayerExit();
            }
            // Можно добавить лог расстояния каждый кадр, но это заспамит – закомментировано
            // else { Debug.Log($"[{gameObject.name}] Distance: {distance}"); }
        }

        if (isPlayerNear && Input.GetKeyDown(interactionKey))
        {
            Debug.Log($"[{gameObject.name}] Нажата клавиша {interactionKey} – выполняется взаимодействие");
            PerformInteraction();
        }
    }

    // Триггеры работают только в новом режиме (useLegacyDistanceCheck = false)
    private void OnTriggerEnter2D(Collider2D other) => HandleTriggerEnter(other.gameObject);
    private void OnTriggerExit2D(Collider2D other) => HandleTriggerExit(other.gameObject);
    private void OnTriggerEnter(Collider other) => HandleTriggerEnter(other.gameObject);
    private void OnTriggerExit(Collider other) => HandleTriggerExit(other.gameObject);

    private void HandleTriggerEnter(GameObject other)
    {
        if (useLegacyDistanceCheck)
        {
            // В легаси-режиме игнорируем триггеры
            return;
        }
        if (player == null) return;

        // Проверяем, является ли вошедший объект тем же, что и назначенный игрок (или по тегу, если ручного нет)
        bool isPlayerObj = (manualPlayer != null && other == manualPlayer) || other.CompareTag(playerTag);
        if (!isPlayerObj)
        {
            Debug.Log($"[{gameObject.name}] Trigger Enter: {other.name} – не игрок, игнорируем");
            return;
        }

        playerCollidersInside++;
        Debug.Log($"[{gameObject.name}] Trigger Enter: {other.name}. Счётчик коллайдеров игрока: {playerCollidersInside}");
        if (playerCollidersInside == 1)
        {
            Debug.Log($"[{gameObject.name}] Первый коллайдер игрока вошёл – вызываем OnPlayerEnter()");
            OnPlayerEnter();
        }
    }

    private void HandleTriggerExit(GameObject other)
    {
        if (useLegacyDistanceCheck) return;
        if (player == null) return;

        bool isPlayerObj = (manualPlayer != null && other == manualPlayer) || other.CompareTag(playerTag);
        if (!isPlayerObj)
        {
            Debug.Log($"[{gameObject.name}] Trigger Exit: {other.name} – не игрок, игнорируем");
            return;
        }

        playerCollidersInside = Mathf.Max(0, playerCollidersInside - 1); // защита от отрицательного
        Debug.Log($"[{gameObject.name}] Trigger Exit: {other.name}. Счётчик коллайдеров игрока: {playerCollidersInside}");
        if (playerCollidersInside == 0)
        {
            Debug.Log($"[{gameObject.name}] Последний коллайдер игрока вышел – вызываем OnPlayerExit()");
            OnPlayerExit();
        }
    }

    private void OnPlayerEnter()
    {
        isPlayerNear = true;
        if (hintObject != null)
        {
            hintObject.SetActive(true);
            Debug.Log($"[{gameObject.name}] Hint включён");
        }
        else
        {
            Debug.Log($"[{gameObject.name}] Hint отсутствует, ничего не делаем");
        }
    }

    private void OnPlayerExit()
    {
        isPlayerNear = false;
        if (hintObject != null)
        {
            hintObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Hint выключен");
        }
    }

    void PerformInteraction()
    {
        if (!isPlayerNear)
        {
            Debug.LogWarning($"[{gameObject.name}] Попытка взаимодействия, но игрок не рядом – пропускаем");
            return;
        }

        Debug.Log($"[{gameObject.name}] Выполняется взаимодействие");

        PlayRandomInteractionSound();

        if (flipSpriteOnInteract && spriteRenderer != null)
        {
            spriteRenderer.flipY = !spriteRenderer.flipY;
            Debug.Log($"[{gameObject.name}] Sprite перевёрнут: flipY = {spriteRenderer.flipY}");
        }
        else if (flipSpriteOnInteract && spriteRenderer == null)
        {
            Debug.LogWarning($"[{gameObject.name}] flipSpriteOnInteract = true, но SpriteRenderer не найден");
        }

        if (objectToDeactivate != null)
        {
            objectToDeactivate.SetActive(false);
            Debug.Log($"[{gameObject.name}] Объект '{objectToDeactivate.name}' деактивирован");
        }

        onInteract.Invoke();
        Debug.Log($"[{gameObject.name}] Событие onInteract вызвано");
    }

    void PlayRandomInteractionSound()
    {
        if (interactionSounds != null && interactionSounds.Length > 0 && audioSource != null)
        {
            int randomIndex = Random.Range(0, interactionSounds.Length);
            audioSource.PlayOneShot(interactionSounds[randomIndex]);
            Debug.Log($"[{gameObject.name}] Воспроизведён звук #{randomIndex}: {interactionSounds[randomIndex].name}");
        }
        else
        {
            if (interactionSounds == null || interactionSounds.Length == 0)
                Debug.Log($"[{gameObject.name}] Нет звуков для воспроизведения");
            else if (audioSource == null)
                Debug.LogWarning($"[{gameObject.name}] AudioSource отсутствует");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}