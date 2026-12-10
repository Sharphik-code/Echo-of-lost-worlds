using UnityEngine;

public class PlayerFakeSwapTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject realPlayer;          // Настоящий игрок
    public SpriteRenderer SR;
    [SerializeField] private GameObject fakePlayer;          // Фальшивка
    [SerializeField] private PlayerCameraFollow cameraFollow; // Скрипт камеры
    [SerializeField] private float checkInterval = 0.2f;     // Интервал проверки положения
    [SerializeField] private float swapCooldown = 0.5f;      // Задержка между переключениями

    private Collider2D triggerCollider;
    private bool isSwapping = false;
    private float lastSwapTime = -1f;
    public TopDownCharacterController REALTDCC;
    public SpriteRenderer REALSR;
    public Collider2D REALCL;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        // Запускаем повторяющуюся проверку
        InvokeRepeating(nameof(CheckPlayerState), 0f, checkInterval);
    }

    private void CheckPlayerState()
    {
        // Если уже происходит переключение или не прошло достаточно времени после последнего – пропускаем
        if (isSwapping) return;
        if (Time.time - lastSwapTime < swapCooldown) return;

        bool isRealActive = !fakePlayer.activeSelf;
        bool isFakeActive = fakePlayer.activeSelf;

        if (isRealActive)
        {
            // Если настоящий игрок внутри триггера – меняем на фальшивку
            if (IsInsideTrigger(realPlayer.transform.position))
            {
                SR.flipX = false;
                SwapToFake();
            }
        }
        else if (isFakeActive)
        {
            // Если фальшивка снаружи триггера – возвращаем настоящего
            if (!IsInsideTrigger(fakePlayer.transform.position))
            {
                SwapToReal();
            }
        }
    }

    // Проверка, находится ли точка внутри коллайдера-триггера
    private bool IsInsideTrigger(Vector3 position)
    {
        return triggerCollider.OverlapPoint(position);
    }

    private void SwapToFake()
    {
        isSwapping = true;
        lastSwapTime = Time.time;

        // Деактивируем реального игрока
        //realPlayer.SetActive(false);

        REALTDCC.enabled = false;
        REALSR.enabled = false;
        REALCL.enabled = false;

        // Перемещаем фальшивку на его место
        fakePlayer.transform.position = realPlayer.transform.position;

        // Активируем фальшивку
        fakePlayer.SetActive(true);

        // Перенаправляем камеру
        if (cameraFollow != null)
            cameraFollow.target = fakePlayer.transform;

        isSwapping = false;
    }

    private void SwapToReal()
    {
        isSwapping = true;
        lastSwapTime = Time.time;

        // Перемещаем реального игрока на место фальшивки
        realPlayer.transform.position = fakePlayer.transform.position;

        // Деактивируем фальшивку
        fakePlayer.SetActive(false);

        // Активируем реального игрока
        REALTDCC.enabled = true;
        REALSR.enabled = true;
        REALCL.enabled = true;

        // Принудительно задаём направление и останавливаем движение (исправляем анимацию)
        var controller = realPlayer.GetComponent<TopDownCharacterController>();
        if (controller != null)
        {
            // Используем последнее направление фальшивки или стандартное вниз
            Vector2 fakeDir = Vector2.down; // можно сохранять направление фальшивки, если нужно
            // Но проще задать вниз – игрок потом сам обновит при движении
            controller.SetDirectionAndStop(Vector2.down);
        }

        // Возвращаем камеру
        if (cameraFollow != null)
            cameraFollow.target = realPlayer.transform;

        isSwapping = false;
    }
    public void Update()
    {

        if (fakePlayer.activeSelf)
        {
            realPlayer.transform.position = fakePlayer.transform.position;
            Debug.LogWarning("Работает!");
        }
    }
}