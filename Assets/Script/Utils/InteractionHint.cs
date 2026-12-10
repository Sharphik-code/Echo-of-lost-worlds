using UnityEngine;
using UnityEngine.UI;

public class InteractionHint : MonoBehaviour
{
    public float interactionDistance = 3f; // Дистанция для появления подсказки
    public GameObject hintUI; // Ссылка на UI-элемент с подсказкой (например, Text или Panel)
    public string playerTag = "Player"; // Тег игрока

    private Transform playerTransform;
    private bool playerInRange;

    void Start()
    {
        // Находим игрока по тегу
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure you have an object with tag 'Player'");
        }

        // Скрываем подсказку в начале
        if (hintUI != null)
        {
            hintUI.SetActive(false);
        }
    }

    void Update()
    {
        if (playerTransform == null || hintUI == null) return;

        // Проверяем дистанцию до игрока
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        bool shouldShowHint = distance <= interactionDistance;

        // Если состояние изменилось, обновляем UI
        if (shouldShowHint != playerInRange)
        {
            playerInRange = shouldShowHint;
            hintUI.SetActive(playerInRange);
        }
    }

    // Альтернативный вариант с триггером (раскомментируйте, если нужно)
    /*
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            hintUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            hintUI.SetActive(false);
        }
    }
    */
}