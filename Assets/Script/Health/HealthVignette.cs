using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HealthVignette : MonoBehaviour
{
    [Header("Vignette Settings")]
    public float maxIntensity = 0.6f;
    public Color damageColor = Color.red;
    public float effectSpeed = 5f;
    
    private Volume _volume;
    private Vignette _vignette;
    private float _targetIntensity;
    private bool _isInitialized = false;

    void Start()
    {
        Debug.Log("Префаб с виньетированием загружен на сцену!");
        Debug.Log("HealthVignette Start called");
        
        // Инициализация Volume
        _volume = GetComponent<Volume>();
        if (_volume == null)
        {
            Debug.LogError("Volume component not found!");
            return;
        }

        if (_volume.profile == null)
        {
            Debug.LogError("Volume profile is null!");
            return;
        }

        // Пытаемся получить Vignette
        if (_volume.profile.TryGet(out _vignette))
        {
            _vignette.active = true;
            _isInitialized = true;
            Debug.Log("Vignette initialized successfully");
        }
        else
        {
            Debug.LogError("Vignette not found in volume profile! Please add Vignette override to the volume.");
            return;
        }
        
        // Подписываемся на события
        HealthSystem.OnHealthChanged += HandleHealthChanged;
        HealthSystem.OnPlayerRegistered += HandlePlayerRegistered;
        Debug.Log("Subscribed to health events");
        
        // Устанавливаем начальные значения
        _vignette.intensity.value = 0f;
        _vignette.color.value = damageColor;
    }
    
    void OnDestroy()
    {
        HealthSystem.OnHealthChanged -= HandleHealthChanged;
        HealthSystem.OnPlayerRegistered -= HandlePlayerRegistered;
    }
    
    private void HandleHealthChanged(float healthPercent)
    {
        if (!_isInitialized) return;
        
        _targetIntensity = (1 - healthPercent) * maxIntensity;
        Debug.Log($"Health changed: {healthPercent * 100}%, Target intensity: {_targetIntensity}");
    }
    
    private void HandlePlayerRegistered(HealthSystem healthSystem)
    {
        if (!_isInitialized) return;
        
        float healthPercent = healthSystem.GetHealthPercent();
        _targetIntensity = (1 - healthPercent) * maxIntensity;
        Debug.Log($"Player registered. Health: {healthPercent * 100}%");
    }

    void Update()
    {
        if (!_isInitialized || _vignette == null) return;
        
        // Плавное применение эффекта
        float currentIntensity = _vignette.intensity.value;
        _vignette.intensity.value = Mathf.Lerp(
            currentIntensity, 
            _targetIntensity, 
            Time.deltaTime * effectSpeed
        );
        
        _vignette.color.value = damageColor;
        _vignette.active = _vignette.intensity.value > 0.01f;
        
        // Отладочный лог (можно убрать потом)
        if (Time.frameCount % 60 == 0) // Логируем раз в секунду
        {
            Debug.Log($"Current intensity: {_vignette.intensity.value}, Target: {_targetIntensity}");
        }
    }
}