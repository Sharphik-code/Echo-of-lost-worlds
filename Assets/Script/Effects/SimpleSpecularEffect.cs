using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimpleSpecularEffect : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 300f;
    public float fadeSpeed = 2f;
    public Vector2 startPosition = new Vector2(-150, 0);
    
    private RectTransform rectTransform;
    private Image image;
    private Vector2 currentPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        
        // Начальная позиция
        rectTransform.anchoredPosition = startPosition;
        currentPosition = startPosition;
        
        // Начальный цвет
        image.color = new Color(1, 1, 1, 0);
    }

    void Update()
    {
        // Движение справа налево
        currentPosition.x += moveSpeed * Time.deltaTime;
        rectTransform.anchoredPosition = currentPosition;
        
        // Расчет альфа-канала (появление и исчезновение)
        float progress = (currentPosition.x - startPosition.x) / 300f;
        float alpha = Mathf.Sin(progress * Mathf.PI) * 0.7f;
        image.color = new Color(1, 1, 1, alpha);
        
        // Уничтожение когда эффект завершен
        if (progress > 1f)
        {
            Destroy(gameObject);
        }
    }
}