using UnityEngine;
using TMPro;

public class CreditsScroll : MonoBehaviour
{
    public float scrollSpeed = 50f;
    public float startDelay = 2f; // Задержка перед началом
    public float endYPosition = 2000f; // Конечная позиция

    private RectTransform rectTransform;
    private float currentDelay;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        currentDelay = startDelay;
    }

    void Update()
    {
        if (currentDelay > 0)
        {
            currentDelay -= Time.deltaTime;
            return;
        }

        // Плавно перемещаем вверх
        rectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

        // Если текст ушел слишком высоко, можно остановить или перезапустить
        if (rectTransform.anchoredPosition.y > endYPosition)
        {
            // Остановить или перезагрузить сцену
            Debug.Log("Credits finished!");
            enabled = false;
        }
    }
}