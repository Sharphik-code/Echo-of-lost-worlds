using UnityEngine;

public class TimeStopTrigger : MonoBehaviour
{
    [Header("Settings")]
    public GameObject objectToActivate; // Объект, который нужно активировать
    public KeyCode cancelKey = KeyCode.Escape; // Клавиша для отмены

    private bool isActive = false;
    private TopDownCharacterController playerController; // Ссылка на контроллер игрока

    void Start()
    {
        // Находим игрока по тегу и получаем его контроллер
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerController = player.GetComponent<TopDownCharacterController>();
        else
            Debug.LogWarning("Player not found! Movement lock won't work.");
    }

    void Update()
    {
        // Проверяем нажатие клавиши отмены, если триггер активен
        if (isActive && Input.GetKeyDown(cancelKey))
        {
            DeactivateTimeStop();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что триггер активирован игроком
        if (other.CompareTag("Player") && !isActive)
        {
            ActivateTimeStop();
        }
    }

    // Функция активации остановки времени
    public void ActivateTimeStop()
    {
        if (isActive) return;

        isActive = true;

        // Активируем объект
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
        }

        // Блокируем движение игрока (без заморозки времени)
        if (playerController != null)
            playerController.LockMovement(true);

        // Останавливаем время
        //Time.timeScale = 0f;

        // Опционально: скрываем курсор (если это UI-меню)
        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;

        Debug.Log("Time stop activated");
    }

    // Функция деактивации остановки времени
    public void DeactivateTimeStop()
    {
        if (!isActive) return;

        isActive = false;

        // Деактивируем объект
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(false);
        }

        // Разблокируем движение игрока
        if (playerController != null)
            playerController.LockMovement(false);

        // Возвращаем нормальную скорость времени
        //Time.timeScale = 1f;

        // Опционально: возвращаем курсор в прежнее состояние
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;

        Debug.Log("Time stop deactivated");
    }

    // Опционально: деактивация при выходе из триггера
    // void OnTriggerExit(Collider other)
    // {
    //     if (other.CompareTag("Player") && isActive)
    //     {
    //         DeactivateTimeStop();
    //     }
    // }
}