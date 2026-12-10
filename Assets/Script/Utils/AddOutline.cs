using UnityEngine;
using UnityEngine.UI;

public class AddOutline : MonoBehaviour
{
    public Color outlineColor = Color.black;
    public float distance = 1f;

    void Start()
    {
        Text mainText = GetComponent<Text>();
        GameObject parent = new GameObject("Outline");
        parent.transform.SetParent(transform);
        parent.transform.localPosition = Vector3.zero;

        // Создаём 4 дубликата для смещений
        Vector2[] offsets = { 
            new Vector2(distance, 0), new Vector2(-distance, 0),
            new Vector2(0, distance), new Vector2(0, -distance)
        };

        foreach (var offset in offsets)
        {
            Text outlineText = Instantiate(mainText, parent.transform);
            outlineText.color = outlineColor;
            outlineText.transform.localPosition = (Vector3)offset;
            outlineText.text = mainText.text;
        }

        // Основной текст поверх обводки
        mainText.transform.SetAsLastSibling();
    }
}