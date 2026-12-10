using UnityEngine;
using UnityEngine.EventSystems;

public class RotatingObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Настройки вращения")]
    [SerializeField] private float baseRotationSpeed = 90f; // Скорость в градусах/сек
    [SerializeField] private float slowRotationSpeed = 30f; // Замедленная скорость
    [SerializeField] private float smoothTime = 0.3f; // Время сглаживания

    private float currentSpeed;
    private float velocityRef; // Для SmoothDamp
    private bool isHovered = false;

    void Start()
    {
        currentSpeed = baseRotationSpeed;
    }

    void Update()
    {
        // Плавное изменение скорости
        float targetSpeed = isHovered ? slowRotationSpeed : baseRotationSpeed;
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref velocityRef, smoothTime);

        // Вращение по оси Z
        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    // Опционально: методы для ручного управления (если нужно из кода)
    public void SetHoverState(bool hovered)
    {
        isHovered = hovered;
    }

    public void SetRotationSpeeds(float baseSpeed, float slowSpeed)
    {
        baseRotationSpeed = baseSpeed;
        slowRotationSpeed = slowSpeed;
    }
}