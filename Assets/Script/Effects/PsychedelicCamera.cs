using UnityEngine;

public class PsychedelicCamera : MonoBehaviour
{
    [Header("Color Settings")]
    public float colorChangeSpeed = 0.5f;
    public float saturation = 1f;
    public float brightness = 1f;

    [Header("Movement Settings")]
    public float wobbleIntensity = 0.1f;
    public float wobbleSpeed = 2f;

    private Camera mainCamera;
    private float hueValue;
    private Vector3 originalPosition;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        originalPosition = transform.position;
        hueValue = Random.Range(0f, 1f); // Начальный случайный цвет
    }

    void Update()
    {
        // Циклическое изменение цвета HSV
        hueValue += colorChangeSpeed * Time.deltaTime;
        if (hueValue > 1f) hueValue = 0f;

        // Преобразование HSV в RGB
        Color newColor = Color.HSVToRGB(hueValue, saturation, brightness);
        mainCamera.backgroundColor = newColor;

        // Покачивание камеры
        /*float wobbleX = Mathf.Sin(Time.time * wobbleSpeed) * wobbleIntensity;
        float wobbleY = Mathf.Cos(Time.time * wobbleSpeed * 0.7f) * wobbleIntensity;
        transform.position = originalPosition + new Vector3(wobbleX, wobbleY, 0);*/
    }
}