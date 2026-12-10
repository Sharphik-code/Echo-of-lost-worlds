using UnityEngine;

public class SoftBackgroundCycler : MonoBehaviour
{
    [Header("Настройки цветов")]
    [Tooltip("Массив цветов для циклического перехода")]
    public Color[] colors = new Color[]
    {
        new Color(0.05f, 0.05f, 0.10f), // очень тёмный синий
        new Color(0.08f, 0.08f, 0.20f),
        new Color(0.03f, 0.03f, 0.30f),
        new Color(0.12f, 0.12f, 0.25f)
    };

    [Header("Скорость перелива")]
    [Tooltip("Длительность полного цикла в секундах")]
    public float cycleDuration = 8f;

    private Camera cam;
    private int currentIndex;
    private int nextIndex;
    private float timer;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (colors.Length == 0)
        {
            Debug.LogError("Добавьте цвета в массив!");
            return;
        }

        currentIndex = 0;
        nextIndex = 1;
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Плавно переходим от текущего цвета к следующему
        float t = Mathf.PingPong(timer, cycleDuration) / cycleDuration;
        cam.backgroundColor = Color.Lerp(colors[currentIndex], colors[nextIndex], t);

        // Когда достигнут конец цикла, переключаем индексы
        if (timer >= cycleDuration)
        {
            timer = 0f;
            currentIndex = nextIndex;
            nextIndex = (nextIndex + 1) % colors.Length;
        }
    }
}