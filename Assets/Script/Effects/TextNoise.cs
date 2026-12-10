using UnityEngine;
using System.Collections;
using System.Text;

public class TextNoise : MonoBehaviour
{
    [Header("Настройки шума")]
    [SerializeField] private float noiseInterval = 0.3f;
    [SerializeField] private float noiseIntensity = 0.1f;
    [SerializeField] private bool enableNoise = true;
    
    [Header("Символы для замены")]
    [SerializeField] private string noiseCharacters = "#@%$";
    
    private UnityEngine.UI.Text textComponent;
    private Coroutine noiseCoroutine;
    private string currentDisplayText;
    private bool wasTyping = false;
    
    void Start()
    {
        textComponent = GetComponent<UnityEngine.UI.Text>();
        
        if (textComponent != null)
        {
            currentDisplayText = textComponent.text;
            
            if (enableNoise)
            {
                StartNoise();
            }
        }
        else
        {
            Debug.LogError("Text component not found!");
        }
    }
    
    void OnEnable()
    {
        if (enableNoise && textComponent != null)
        {
            StartNoise();
        }
    }
    
    void OnDisable()
    {
        StopNoise();
    }
    
    void Update()
    {
        // Отслеживаем изменения текста без доступа к DialogueSystem
        if (textComponent != null && textComponent.text != currentDisplayText)
        {
            // Если текст изменился и он не пустой, обновляем нашу копию
            if (!string.IsNullOrEmpty(textComponent.text))
            {
                currentDisplayText = textComponent.text;
                wasTyping = true; // Предполагаем, что это начало печати
            }
        }
        
        // Определяем закончилась ли печать по стабильности текста
        if (wasTyping && textComponent != null && !string.IsNullOrEmpty(textComponent.text))
        {
            // Если текст не менялся несколько кадров - считаем что печать закончилась
            wasTyping = false;
        }
    }
    
    public void StartNoise()
    {
        if (noiseCoroutine != null)
        {
            StopCoroutine(noiseCoroutine);
        }
        noiseCoroutine = StartCoroutine(NoiseCoroutine());
    }
    
    public void StopNoise()
    {
        if (noiseCoroutine != null)
        {
            StopCoroutine(noiseCoroutine);
            noiseCoroutine = null;
        }
        
        // Восстанавливаем оригинальный текст
        if (textComponent != null && !string.IsNullOrEmpty(currentDisplayText))
        {
            textComponent.text = currentDisplayText;
        }
    }
    
    public void SetNoiseIntensity(float intensity)
    {
        noiseIntensity = Mathf.Clamp01(intensity);
    }
    
    public void SetNoiseInterval(float interval)
    {
        noiseInterval = Mathf.Max(0.01f, interval);
    }
    
    private IEnumerator NoiseCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(noiseInterval);
            
            if (!string.IsNullOrEmpty(currentDisplayText) && 
                noiseIntensity > 0 && 
                !wasTyping && 
                textComponent != null)
            {
                ApplyNoise();
            }
        }
    }
    
    private void ApplyNoise()
    {
        if (string.IsNullOrEmpty(currentDisplayText) || wasTyping) return;
        
        StringBuilder noisyText = new StringBuilder(currentDisplayText);
        bool textChanged = false;
        
        for (int i = 0; i < currentDisplayText.Length; i++)
        {
            // Пропускаем пробелы и переносы строк
            if (char.IsWhiteSpace(currentDisplayText[i]))
                continue;
            
            // Случайно заменяем символы в зависимости от интенсивности
            if (Random.Range(0f, 1f) < noiseIntensity)
            {
                // Выбираем случайный символ из noiseCharacters
                char noiseChar = noiseCharacters[Random.Range(0, noiseCharacters.Length)];
                noisyText[i] = noiseChar;
                textChanged = true;
            }
        }
        
        if (textChanged)
        {
            textComponent.text = noisyText.ToString();
            
            // Через короткое время восстанавливаем оригинальный текст
            StartCoroutine(RestoreTextAfterDelay(noiseInterval * 0.5f));
        }
    }
    
    private IEnumerator RestoreTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (textComponent != null && !string.IsNullOrEmpty(currentDisplayText))
        {
            textComponent.text = currentDisplayText;
        }
    }
}