using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Настройки эффекта")]
    [SerializeField] private float charactersPerSecond = 20f; // Скорость печати (символов в секунду)
    [SerializeField] private float startDelay = 0.5f; // Задержка перед началом
    [SerializeField] private AudioClip typeSound; // Звук печати (опционально)
    
    [Header("Дополнительные эффекты")]
    [SerializeField] private bool usePunctuationDelay = true; // Задержка на знаках препинания
    [SerializeField] private float punctuationDelayMultiplier = 4f;
    
    private Text uiText;
    private TextMeshProUGUI tmpText;
    private string fullText;
    private AudioSource audioSource;

    [SerializeField] private string message = "Ты не знаешь своей цели... Пока.";
    
    public void Start()
    {
        StartTypewriter(message);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //SkipAnimation();
        }
    }
    
    private void Awake()
    {
        
        // Получаем компоненты текста
        uiText = GetComponent<Text>();
        tmpText = GetComponent<TextMeshProUGUI>();
        
        // Создаем AudioSource если есть звук
        if (typeSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }
    
    // Запуск эффекта
    public void StartTypewriter(string text)
    {
        fullText = text;
        StartCoroutine(TypeText());
    }
    
    // Запуск эффекта с текущим текстом
    public void StartTypewriter()
    {
        if (uiText != null) fullText = uiText.text;
        else if (tmpText != null) fullText = tmpText.text;
        
        StartCoroutine(TypeText());
    }
    
    private IEnumerator TypeText()
    {
        // Очищаем текст
        if (uiText != null) uiText.text = "";
        if (tmpText != null) tmpText.text = "";
        
        yield return new WaitForSeconds(startDelay);
        
        float delay = 1f / charactersPerSecond;
        string currentText = "";
        
        for (int i = 0; i < fullText.Length; i++)
        {
            currentText += fullText[i];
            
            // Обновляем текст
            if (uiText != null) uiText.text = currentText;
            if (tmpText != null) tmpText.text = currentText;
            
            // Проверяем на знаки препинания для дополнительной задержки
            float currentDelay = delay;
            if (usePunctuationDelay && i < fullText.Length - 1)
            {
                char currentChar = fullText[i];
                if (IsPunctuation(currentChar))
                {
                    currentDelay *= punctuationDelayMultiplier;
                }
            }
            
            // Проигрываем звук
            if (typeSound != null && audioSource != null && !char.IsWhiteSpace(fullText[i]))
            {
                audioSource.PlayOneShot(typeSound);
            }
            
            yield return new WaitForSeconds(currentDelay);
        }
    }
    
    private bool IsPunctuation(char character)
    {
        return character == '.' || character == '!' || character == '?' || 
               character == ',' || character == ';' || character == ':';
    }
    
    // Пропустить анимацию и показать весь текст сразу
    public void SkipAnimation()
    {
        StopAllCoroutines();
        
        if (uiText != null) uiText.text = fullText;
        if (tmpText != null) tmpText.text = fullText;
    }
    
    // Остановить анимацию
    public void StopAnimation()
    {
        StopAllCoroutines();
    }
}