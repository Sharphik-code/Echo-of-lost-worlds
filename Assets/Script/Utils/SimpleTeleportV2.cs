using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SimpleTeleportV2 : MonoBehaviour
{
    public Transform teleportPoint;
    public GameObject fadePanel;
    public Text hintText;

    private bool playerInRange = false;
    private bool isTeleporting = false;

    void Start()
    {
        // ��������� ��������� ������ ����������
        if (fadePanel != null)
        {
            // ��������� CanvasGroup ���� ��� ���
            CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = fadePanel.AddComponent<CanvasGroup>();

            // ������������� ���������� � ��������
            cg.alpha = 0f;
            fadePanel.SetActive(true);
        }

        // �������� ���������
        if (hintText != null)
            hintText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isTeleporting)
        {
            StartCoroutine(Teleport());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (hintText != null)
                hintText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (hintText != null)
                hintText.gameObject.SetActive(false);
        }
    }

    IEnumerator Teleport()
    {
        isTeleporting = true;

        // ����������
        if (fadePanel != null)
            yield return StartCoroutine(Fade(0f, 1f, 0.3f));

        yield return new WaitForSeconds(0.2f);

        // ��������
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && teleportPoint != null)
        {
            // �������� Rigidbody2D ������
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            // ��������� �������� ���� �����
            Vector2 originalVelocity = Vector2.zero;
            if (rb != null)
            {
                originalVelocity = rb.linearVelocity;
            }

            // �������������
            player.transform.position = teleportPoint.position;

            // ��������������� ��������
            if (rb != null)
            {
                rb.linearVelocity = originalVelocity;
            }

            // ����� ���������� ������ ���� ��� �� �������� �������� ��������
            Camera mainCamera = Camera.main;
            if (mainCamera != null && mainCamera.transform.parent != player.transform)
            {
                Vector3 cameraPos = mainCamera.transform.position;
                cameraPos.x = teleportPoint.position.x;
                cameraPos.y = teleportPoint.position.y;
                mainCamera.transform.position = cameraPos;
            }
        }

        yield return new WaitForSeconds(0.2f);

        // ����������
        if (fadePanel != null)
            yield return StartCoroutine(Fade(1f, 0f, 0.3f));

        isTeleporting = false;
    }

    IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (fadePanel == null) yield break;

        CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();
        if (cg == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }

        cg.alpha = endAlpha;
    }
}