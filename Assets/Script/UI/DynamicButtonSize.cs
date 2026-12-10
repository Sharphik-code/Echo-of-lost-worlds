using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Меняет размер RectTransform кнопки в зависимости от объёма текста.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class DynamicButtonSize : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Text label;          // компонент текста внутри кнопки

    [Header("Настройки")]
    [SerializeField] private Vector2 padding = new Vector2(30f, 15f);
    [SerializeField] private bool adjustWidth = true;
    [SerializeField] private bool adjustHeight = true;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (label == null)
            label = GetComponentInChildren<Text>();
    }

    private void Start()
    {
        UpdateSize();
    }

    /// <summary>
    /// Установить новый текст и сразу подогнать размер.
    /// </summary>
    public void SetText(string newText)
    {
        if (label != null)
        {
            label.text = newText;
            UpdateSize();
        }
    }

    /// <summary>
    /// Принудительно пересчитать размер кнопки под текущий текст.
    /// Вызывайте вручную, если меняете текст не через SetText.
    /// </summary>
    public void UpdateSize()
    {
        if (label == null || rectTransform == null)
            return;

        // Заставляем Canvas пересчитать предпочтительные размеры текста (preferredWidth/Height)
        Canvas.ForceUpdateCanvases();

        Vector2 textSize = new Vector2(label.preferredWidth, label.preferredHeight);
        Vector2 targetSize = rectTransform.sizeDelta;

        if (adjustWidth)
            targetSize.x = textSize.x + padding.x;
        if (adjustHeight)
            targetSize.y = textSize.y + padding.y;

        rectTransform.sizeDelta = targetSize;
    }

#if UNITY_EDITOR
    // Чтобы видеть изменения в редакторе при редактировании текста или отступов
    private void OnValidate()
    {
        if (Application.isPlaying || this == null)
            return;

        // Отложенный вызов, чтобы не мешать процессу редактирования
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null)
                UpdateSize();
        };
    }
#endif
}