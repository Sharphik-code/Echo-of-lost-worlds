using UnityEngine;
using UnityEngine.UI;

public class MovementStaminaSlider : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private Rigidbody2D targetRigidbody2D; // Для 2D объектов
    
    [Header("Настройки расхода")]
    [SerializeField] private float depletionRate = 0.5f; // Базовая скорость расхода
    [SerializeField] private float velocityMultiplier = 2f; // Множитель скорости
    
    [Header("Настройки восстановления")]
    [SerializeField] private float regenerationRate = 0.3f; // Скорость восстановления
    [SerializeField] private float regenerationDelay = 1f; // Задержка перед восстановлением
    
    [Header("Пороговые значения")]
    [SerializeField] private float minVelocityThreshold = 0.1f; // Минимальная скорость для начала расхода
    [SerializeField] private float maxVelocityForMaxDepletion = 10f; // Скорость при которой расход максимален
    
    private float currentStamina;
    private float timeSinceLastMovement;
    private Vector3 lastPosition;
    public GameObject NastPlayer;
    
    void Start()
    {
        // Инициализация значений
        if (staminaSlider != null)
        {
            currentStamina = staminaSlider.maxValue;
            staminaSlider.value = currentStamina;
        }
        
        lastPosition = transform.position;
    }
    
    void Update()
    {
        if (staminaSlider == null) return;
        
        // Рассчитываем текущую скорость
        float currentVelocity = CalculateCurrentVelocity();
        
        // Проверяем, движется ли объект
        if (currentVelocity > minVelocityThreshold)
        {
            timeSinceLastMovement = 0f;
            DepleteStamina(currentVelocity);
        }
        else
        {
            timeSinceLastMovement += Time.deltaTime;
            
            // Восстанавливаем stamina после задержки
            if (timeSinceLastMovement >= regenerationDelay)
            {
                RegenerateStamina();
            }
        }
        
        // Обновляем значение слайдера
        staminaSlider.value = currentStamina;
        if(currentStamina <= 0)
            NastPlayer.GetComponent<TopDownCharacterController>().speed = 0;
        else
            NastPlayer.GetComponent<TopDownCharacterController>().speed = 3;
    }
    
    private float CalculateCurrentVelocity()
    {
        // Способ 1: Через Rigidbody2D (рекомендуется для 2D)
        if (targetRigidbody2D != null)
        {
            return targetRigidbody2D.linearVelocity.magnitude;
        }
        
        // Способ 2: Через изменение позиции (если нет Rigidbody2D)
        Vector3 currentPosition = transform.position;
        float velocity = (currentPosition - lastPosition).magnitude / Time.deltaTime;
        lastPosition = currentPosition;
        
        return velocity;
    }
    
    private void DepleteStamina(float velocity)
    {
        // Нормализуем скорость относительно максимальной
        float normalizedVelocity = Mathf.Clamp01(velocity / maxVelocityForMaxDepletion);
        
        // Рассчитываем скорость расхода на основе скорости движения
        float depletionSpeed = depletionRate * normalizedVelocity * velocityMultiplier;
        
        // Уменьшаем stamina
        currentStamina -= depletionSpeed * Time.deltaTime;
        currentStamina = Mathf.Clamp(currentStamina, staminaSlider.minValue, staminaSlider.maxValue);
    }
    
    private void RegenerateStamina()
    {
        // Восстанавливаем stamina
        currentStamina += regenerationRate * Time.deltaTime;
        currentStamina = Mathf.Clamp(currentStamina, staminaSlider.minValue, staminaSlider.maxValue);
    }
    
    // Методы для внешнего доступа
    public bool HasStamina(float amount = 0f)
    {
        return currentStamina >= amount;
    }
    
    public float GetCurrentStamina()
    {
        return currentStamina;
    }
    
    public void SetStamina(float value)
    {
        currentStamina = Mathf.Clamp(value, staminaSlider.minValue, staminaSlider.maxValue);
    }
    
    public void AddStamina(float amount)
    {
        currentStamina = Mathf.Clamp(currentStamina + amount, staminaSlider.minValue, staminaSlider.maxValue);
    }
    
    // События для анимаций и эффектов
    public System.Action OnStaminaDepleted;
    public System.Action OnStaminaRestored;
    public System.Action<float> OnStaminaChanged; // передает текущее значение stamina
}