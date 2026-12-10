using UnityEngine;
using UnityEngine.UI;

public class ShakingSlider : MonoBehaviour
{
    [Header("Slider Settings")]
    public Slider slider;
    
    [Header("Shake Settings")]
    [Tooltip("Сила тряски в пикселях")]
    public float shakeIntensity = 2f;
    [Tooltip("Продолжительность тряски в секундах")]
    public float shakeDuration = 0.15f;
    [Tooltip("Частота тряски")]
    public int shakeVibrato = 15;
    
    private float previousValue;
    private Vector3 originalPosition;
    private bool isShaking = false;
    private float shakeTimer = 0f;

    void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
            
        previousValue = slider.value;
        originalPosition = slider.transform.localPosition; // Используем localPosition!
        
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    void OnSliderValueChanged(float newValue)
    {
        // Проверяем, уменьшилось ли значение и не трясется ли уже слайдер
        if (newValue < previousValue && !isShaking)
        {
            StartShake();
        }
        
        previousValue = newValue;
    }

    void StartShake()
    {
        isShaking = true;
        shakeTimer = shakeDuration;
        originalPosition = slider.transform.localPosition; // Сохраняем локальную позицию
    }

    void Update()
    {
        if (isShaking)
        {
            ShakeSlider();
        }
    }

    void ShakeSlider()
    {
        shakeTimer -= Time.deltaTime;
        
        if (shakeTimer <= 0f)
        {
            // Плавно возвращаем на исходную позицию
            slider.transform.localPosition = originalPosition;
            isShaking = false;
            return;
        }
        
        // Создаем тряску с помощью шума Перлина
        float xShake = (Mathf.PerlinNoise(Time.time * shakeVibrato, 0) * 2 - 1) * shakeIntensity;
        float yShake = (Mathf.PerlinNoise(0, Time.time * shakeVibrato) * 2 - 1) * shakeIntensity;
        
        Vector3 shakeOffset = new Vector3(xShake, yShake, 0);
        slider.transform.localPosition = originalPosition + shakeOffset; // Используем localPosition
    }

    void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }

    // Метод для принудительной остановки тряски
    public void StopShake()
    {
        isShaking = false;
        shakeTimer = 0f;
        slider.transform.localPosition = originalPosition;
    }
}