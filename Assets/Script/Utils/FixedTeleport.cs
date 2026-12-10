using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FixedTeleport : MonoBehaviour
{
    public Transform teleportPoint;
    public Image fadeImage; // Используем Image вместо Panel
    public Text hintText;

    private bool playerInRange = false;
    private bool isTeleporting = false;

    void Start()
    {
        // Настраиваем затемнение
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(true);
        }

        // Скрываем подсказку
        if (hintText != null)
            hintText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isTeleporting && teleportPoint != null)
        {
            StartCoroutine(TeleportRoutine());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            ShowHint(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            ShowHint(false);
        }
    }

    void ShowHint(bool show)
    {
        if (hintText != null && hintText.gameObject.activeSelf != show)
        {
            hintText.gameObject.SetActive(show);
        }
    }

    IEnumerator TeleportRoutine()
    {
        isTeleporting = true;

        // Затемнение
        yield return StartCoroutine(FadeScreen(0f, 1f, 0.3f));

        // Находим игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Игрок не найден!");
            yield break;
        }

        // Телепорт
        player.transform.position = teleportPoint.position;

        // Ждем немного
        yield return new WaitForSeconds(0.1f);

        // Осветление
        yield return StartCoroutine(FadeScreen(1f, 0f, 0.3f));

        isTeleporting = false;
    }

    IEnumerator FadeScreen(float from, float to, float time)
    {
        if (fadeImage == null) yield break;

        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, elapsed / time);

            Color c = fadeImage.color;
            c.a = alpha;
            fadeImage.color = c;

            yield return null;
        }

        Color finalColor = fadeImage.color;
        finalColor.a = to;
        fadeImage.color = finalColor;
    }
}