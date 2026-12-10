using UnityEngine;
using UnityEngine.UI; // Обязательно для Legacy Text
using System.Collections;

public class LegacyTextEffects : MonoBehaviour
{
    private Text textComponent;

    [Header("Текст для отображения")]
    [TextArea(3, 10)]
    public string fullText = "Ваш текст здесь...";

    [Header("Настройки появления (Печатная машинка)")]
    public bool useTypewriter = true;
    public float typeSpeed = 0.05f;

    [Header("Настройки 'Дыхания' (Пульсация)")]
    public bool usePulse = true;
    public float pulseSpeed = 2f;
    public float minAlpha = 0.4f; // Минимальная прозрачность (0..1)
    public float maxAlpha = 1.0f; // Максимальная прозрачность (0..1)

    void Awake()
    {
        textComponent = GetComponent<Text>();
    }

    void Start()
    {
        if (useTypewriter)
            StartCoroutine(TypeText());
        /*else
            textComponent.text = fullText;*/

        if (usePulse)
            StartCoroutine(PulseEffect());
    }

    // Эффект печатной машинки
    IEnumerator TypeText()
    {
        textComponent.text = "";
        foreach (char letter in fullText.ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    // Плавное изменение прозрачности (эффект дыхания)
    IEnumerator PulseEffect()
    {
        while (true)
        {
            // Используем синус для плавного колебания от 0 до 1
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

            Color color = textComponent.color;
            color.a = Mathf.Lerp(minAlpha, maxAlpha, t);
            textComponent.color = color;

            yield return null;
        }
    }
}
