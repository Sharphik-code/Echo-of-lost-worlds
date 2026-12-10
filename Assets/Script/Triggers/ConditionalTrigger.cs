using UnityEngine;
using System.Collections;

public class ConditionalTrigger : MonoBehaviour
{
    [Header("Settings")]
    public GameObject standardObjectToActivate;   // Объект, активируемый, если HI-объектов нет
    public GameObject alternativeObjectToActivate; // Объект, активируемый, если HI-объекты есть
    public KeyCode cancelKey = KeyCode.Escape;     // Клавиша для отмены
    public float hiCheckRadius = 5f;               // Радиус проверки объектов с тегом HI

    [Header("Optional")]
    public Transform checkCenter;                  // Точка, от которой проверяется радиус (если null - используется позиция игрока)

    private bool isActive = false;          // Активен ли триггер (внутри игрок)
    private bool usingAlternative = false;  // Какой объект сейчас активен (true - альтернативный)
    private bool hiPresent = false;         // Наличие HI-объектов в радиусе в данный момент
    private TopDownCharacterController playerController; // Ссылка на контроллер игрока
    private GameObject player;              // Ссылка на игрока
    private Coroutine checkCoroutine;       // Корoutine для периодической проверки

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerController = player.GetComponent<TopDownCharacterController>();
        else
            Debug.LogWarning("Player not found! Movement lock won't work.");
    }

    void Update()
    {
        // Если триггер активен, проверяем клавишу отмены
        if (isActive && Input.GetKeyDown(cancelKey))
        {
            Deactivate();
        }
    }

    // При входе в триггер
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActive)
        {
            isActive = true;
            // Запускаем периодическую проверку HI-объектов
            if (checkCoroutine == null)
                checkCoroutine = StartCoroutine(CheckHIObjectsPeriodically());
            // Сразу выполняем проверку и активируем нужный объект
            UpdateActivation();
        }
    }

    // При выходе из триггера
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isActive)
        {
            Deactivate();
        }
    }

    // Периодическая проверка наличия HI-объектов в радиусе
    private IEnumerator CheckHIObjectsPeriodically()
    {
        while (isActive)
        {
            bool newHiPresent = CheckForHIObjectsInRadius();
            if (newHiPresent != hiPresent)
            {
                hiPresent = newHiPresent;
                UpdateActivation();
            }
            yield return new WaitForSeconds(0.2f); // Интервал проверки (можно настроить)
        }
        checkCoroutine = null;
    }

    // Проверка: есть ли хотя бы один объект с тегом HI в радиусе
    private bool CheckForHIObjectsInRadius()
    {
        if (player == null) return false;

        Vector3 center = (checkCenter != null) ? checkCenter.position : player.transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, hiCheckRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("HI"))
                return true;
        }
        return false;
    }

    // Обновляет активный объект в зависимости от наличия HI-объектов
    private void UpdateActivation()
    {
        if (hiPresent)
        {
            // Нужно активировать альтернативный объект
            if (!usingAlternative)
            {
                // Деактивируем стандартный, если он был активен
                if (standardObjectToActivate != null)
                    standardObjectToActivate.SetActive(false);

                // Активируем альтернативный
                if (alternativeObjectToActivate != null)
                    alternativeObjectToActivate.SetActive(true);

                usingAlternative = true;

                // Для альтернативного объекта движение НЕ блокируем
                if (playerController != null)
                    playerController.LockMovement(false);

                Debug.Log("Switched to alternative object (HI present)");
            }
        }
        else
        {
            // Нет HI-объектов – активируем стандартный объект
            if (usingAlternative)
            {
                // Деактивируем альтернативный
                if (alternativeObjectToActivate != null)
                    alternativeObjectToActivate.SetActive(false);

                // Активируем стандартный
                if (standardObjectToActivate != null)
                    standardObjectToActivate.SetActive(true);

                usingAlternative = false;

                // Для стандартного объекта блокируем движение игрока
                if (playerController != null)
                    playerController.LockMovement(true);

                Debug.Log("Switched to standard object (no HI)");
            }
            else if (!usingAlternative && standardObjectToActivate != null && !standardObjectToActivate.activeSelf)
            {
                // Если объект ещё не активирован (например, при первом входе)
                standardObjectToActivate.SetActive(true);
                if (playerController != null)
                    playerController.LockMovement(true);
                Debug.Log("Activated standard object");
            }
        }
    }

    // Деактивация всего (выход из триггера или нажатие Escape)
    private void Deactivate()
    {
        if (!isActive) return;

        isActive = false;

        // Останавливаем корутину проверки
        if (checkCoroutine != null)
        {
            StopCoroutine(checkCoroutine);
            checkCoroutine = null;
        }

        // Деактивируем текущий активный объект
        if (usingAlternative)
        {
            if (alternativeObjectToActivate != null)
                alternativeObjectToActivate.SetActive(false);
        }
        else
        {
            if (standardObjectToActivate != null)
                standardObjectToActivate.SetActive(false);
        }

        // Разблокируем движение игрока (на всякий случай)
        if (playerController != null)
            playerController.LockMovement(false);

        usingAlternative = false;
        hiPresent = false;
        Debug.Log("Conditional trigger deactivated");
    }

    // Опционально: если нужно принудительно сбросить состояние (например, при перезагрузке сцены)
    public void ForceReset()
    {
        if (isActive) Deactivate();
    }

    // Для отладки: визуализация радиуса в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = (checkCenter != null) ? checkCenter.position : (player != null ? player.transform.position : transform.position);
        Gizmos.DrawWireSphere(center, hiCheckRadius);
    }
}