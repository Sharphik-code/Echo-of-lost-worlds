using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InsaneButton : MonoBehaviour
{
    public Button button;
    public Camera mainCamera;
    public AudioClip[] crazySounds;
    public GameObject[] uiElements; // Можно добавить текст, другие кнопки и т.д.
    public Text errorText; // Опционально: текст с "ошибками"

    private bool isChaos = false;
    private AudioSource audioSource;
    private string[] errorMessages = {
        "CRITICAL ERROR", "SYSTEM FAILURE", "DON'T TOUCH THAT!",
        "WHY DID YOU CLICK IT?", "YOU DOOMED US ALL", "404: SANITY NOT FOUND"
    };

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        button.onClick.AddListener(StartChaos);
    }

    void StartChaos()
    {
        if (isChaos) return;
        isChaos = true;

        // 1. Бешеный мерцающий фон
        StartCoroutine(FlashCamera());

        // 2. Случайные звуки
        PlayRandomSound();

        // 3. Разлетающийся UI
        foreach (var uiElement in uiElements)
        {
            if (uiElement != null)
            {
                Rigidbody2D rb = uiElement.AddComponent<Rigidbody2D>();
                rb.AddForce(new Vector2(Random.Range(-500, 500), Random.Range(200, 800)));
            }
        }

        // 4. Спам текстом (если есть Text)
        if (errorText != null)
        {
            StartCoroutine(SpamErrors());
        }

        // 5. Тряска камеры
        StartCoroutine(ShakeCamera(2f, 0.2f));
    }

    IEnumerator FlashCamera()
    {
        while (isChaos)
        {
            mainCamera.backgroundColor = new Color(
                Random.value,
                Random.value,
                Random.value
            );
            yield return new WaitForSeconds(0.1f);
        }
        mainCamera.backgroundColor = Color.black; // Возвращаем чёрный
    }

    void PlayRandomSound()
    {
        if (crazySounds.Length > 0)
        {
            AudioClip randomSound = crazySounds[Random.Range(0, crazySounds.Length)];
            audioSource.PlayOneShot(randomSound);
        }
    }

    IEnumerator SpamErrors()
    {
        while (isChaos)
        {
            errorText.text = errorMessages[Random.Range(0, errorMessages.Length)];
            errorText.color = new Color(
                Random.value,
                Random.value,
                Random.value
            );
            yield return new WaitForSeconds(0.3f);
        }
        errorText.text = "";
    }

    IEnumerator ShakeCamera(float duration, float magnitude)
    {
        Vector3 originalPos = mainCamera.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCamera.transform.localPosition = new Vector3(x, y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalPos;
    }
}