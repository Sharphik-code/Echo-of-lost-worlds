using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class CompactRunningText : MonoBehaviour
{
    [Tooltip("Текст для бегущей строки")]
    public string message = "Пример текста...";

    [Tooltip("Скорость прокрутки (пикселей в секунду)")]
    public float speed = 30f;

    [Tooltip("Задержка перед началом движения (секунды)")]
    public float startDelay = 1f;

    private Text _text;
    private RectTransform _rectTransform;
    private float _textWidth;
    private float _startX;
    private bool _isReady;

    private void Awake()
    {
        _text = GetComponent<Text>();
        _rectTransform = GetComponent<RectTransform>();
        _text.text = message;

        // Рассчитываем ширину текста
        Canvas.ForceUpdateCanvases();
        _textWidth = _text.preferredWidth;
        _startX = _rectTransform.anchoredPosition.x;

        // Ждем перед стартом
        Invoke(nameof(StartScrolling), startDelay);
    }

    private void StartScrolling() => _isReady = true;

    private void Update()
    {
        if (!_isReady) return;

        // Двигаем текст влево
        _rectTransform.anchoredPosition -= Vector2.right * (speed * Time.deltaTime);

        // Если текст ушел за границу, возвращаем в начало
        if (_rectTransform.anchoredPosition.x < -_textWidth)
            _rectTransform.anchoredPosition = new Vector2(_startX, _rectTransform.anchoredPosition.y);
    }

    // Можно обновлять текст динамически
    public void SetText(string newText)
    {
        message = newText;
        _text.text = message;
        Canvas.ForceUpdateCanvases();
        _textWidth = _text.preferredWidth;
    }
}