using UnityEngine;

public class PsychedelicObject : MonoBehaviour
{
    [Header("Movement Settings")]
    public float floatSpeed = 1f;
    public float floatHeight = 0.2f;
    public float rotationSpeed = 15f;
    public float scalePulseSpeed = 0.5f;
    public float scalePulseAmount = 0.1f;

    [Header("Material Settings")]
    public float hueShiftSpeed = 0.3f;

    private Vector3 startPosition;
    private Vector3 startScale;
    private Material objectMaterial;
    private float hueOffset;

    void Start()
    {
        startPosition = transform.position;
        startScale = transform.localScale;
        hueOffset = Random.Range(0f, 1f); // Случайный цветовой оттенок

        // Создаем инстанс материала для каждого объекта
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            objectMaterial = Instantiate(renderer.material);
            renderer.material = objectMaterial;
        }
    }

    void Update()
    {
        // Плавное плавание вверх-вниз
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);

        // Медленное вращение
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // Пульсация масштаба
        float scaleFactor = 1f + Mathf.Sin(Time.time * scalePulseSpeed) * scalePulseAmount;
        transform.localScale = startScale * scaleFactor;

        // Изменение цвета материала
        if (objectMaterial != null)
        {
            float hue = Mathf.Repeat(Time.time * hueShiftSpeed + hueOffset, 1f);
            objectMaterial.color = Color.HSVToRGB(hue, 0.8f, 0.9f);
        }
    }
}