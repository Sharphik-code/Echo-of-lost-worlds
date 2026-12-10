using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HoverTextChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Text textComponent;
    private string textBeforeHover;

    void Start()
    {
        textComponent = GetComponent<Text>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (textComponent == null) return;

        // Сохраняем текущий текст (уже локализованный, если используется LocalizedTextUI)
        textBeforeHover = textComponent.text;
        textComponent.text = ">" + textBeforeHover + "<";
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (textComponent == null) return;

        // Восстанавливаем текст, который был до наведения
        textComponent.text = textBeforeHover;
    }
}