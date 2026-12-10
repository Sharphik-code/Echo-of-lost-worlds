using UnityEngine;
using System.Collections;

public class TeleportWithInteraction : MonoBehaviour
{
    [Header("��������� ���������")]
    public Transform teleportDestination;
    public float teleportDelay = 0.3f;
    public bool resetVelocity = true;

    [Header("���������� �������")]
    public GameObject teleportEffectPrefab;
    public float effectDuration = 2f;

    [Header("���������� ������")]
    public GameObject fadeOverlay;
    public float fadeInSpeed = 3f;
    public float fadeOutSpeed = 2f;

    [Header("���������")]
    public GameObject hintObject;
    public string hintText = "Press E to Teleport";

    private bool playerInRange = false;
    private bool isTeleporting = false;
    private GameObject playerObject;

    // ��� ����������
    private CanvasGroup fadeCanvasGroup;
    private bool isFading = false;

    void Start()
    {
        // ������� ������ �� ����
        playerObject = GameObject.FindGameObjectWithTag("Player");

        // ����������� ����������
        if (fadeOverlay != null)
        {
            fadeCanvasGroup = fadeOverlay.GetComponent<CanvasGroup>();
            if (fadeCanvasGroup == null)
            {
                fadeCanvasGroup = fadeOverlay.AddComponent<CanvasGroup>();
            }
            fadeCanvasGroup.alpha = 0;
            fadeOverlay.SetActive(true);
        }

        // ����������� ���������
        if (hintObject != null)
        {
            hintObject.SetActive(false);

            // ���� ��� TextMeshPro ��� ������� Text
            var textMesh = hintObject.GetComponent<TMPro.TextMeshProUGUI>();
            var text = hintObject.GetComponent<UnityEngine.UI.Text>();

            if (textMesh != null) textMesh.text = hintText;
            else if (text != null) text.text = hintText;
        }

        Debug.Log("Teleport system initialized. Player found: " + (playerObject != null));
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isTeleporting)
        {
            StartTeleport();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            ShowHint(true);
            Debug.Log("Player entered teleport zone");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            ShowHint(false);
            Debug.Log("Player left teleport zone");
        }
    }

    void StartTeleport()
    {
        if (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
            {
                Debug.LogError("Player not found!");
                return;
            }
        }

        StartCoroutine(TeleportProcess());
    }

    IEnumerator TeleportProcess()
    {
        isTeleporting = true;
        Debug.Log("Starting teleport process...");

        // ��� 1: ���������� ������
        if (fadeOverlay != null)
        {
            yield return StartCoroutine(FadeScreen(0, 1, fadeInSpeed));
        }
        else
        {
            yield return new WaitForSeconds(0.1f);
        }

        // ��� 2: �������� ����� �������������
        yield return new WaitForSeconds(teleportDelay);

        // ��� 3: ������� ������ ��������� �� ������ �����
        if (teleportEffectPrefab != null && playerObject != null)
        {
            GameObject effect = Instantiate(teleportEffectPrefab,
                playerObject.transform.position,
                Quaternion.identity);
            Destroy(effect, effectDuration);
        }

        // ��� 4: ������������� ������
        if (playerObject != null && teleportDestination != null)
        {
            TeleportPlayer(playerObject);
        }
        else
        {
            Debug.LogError("Teleport destination or player is null!");
        }

        // ��� 5: ������� ������ ��������� �� ����� �����
        if (teleportEffectPrefab != null && teleportDestination != null)
        {
            GameObject effect = Instantiate(teleportEffectPrefab,
                teleportDestination.position,
                Quaternion.identity);
            Destroy(effect, effectDuration);
        }

        // ��� 6: �������� ����� ���������
        yield return new WaitForSeconds(0.1f);

        // ��� 7: ���������� ������
        if (fadeOverlay != null)
        {
            yield return StartCoroutine(FadeScreen(1, 0, fadeOutSpeed));
        }

        isTeleporting = false;
        Debug.Log("Teleport process completed");
    }

    void TeleportPlayer(GameObject player)
    {
        if (player == null || teleportDestination == null) return;

        Debug.Log("Teleporting player to: " + teleportDestination.position);

        // ��������� �������� ���� ����
        Transform originalParent = player.transform.parent;

        // �������������
        player.transform.position = teleportDestination.position;

        // ��������������� ��������
        if (originalParent != null)
        {
            player.transform.SetParent(originalParent);
        }

        // ���������� �������� ���� �����
        if (resetVelocity)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    IEnumerator FadeScreen(float startAlpha, float endAlpha, float speed)
    {
        isFading = true;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = startAlpha;

            float timer = 0;
            float duration = Mathf.Abs(endAlpha - startAlpha) / speed;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                float progress = timer / duration;
                fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, progress);
                yield return null;
            }

            fadeCanvasGroup.alpha = endAlpha;
        }

        isFading = false;
    }

    void ShowHint(bool show)
    {
        if (hintObject != null && hintObject.activeSelf != show)
        {
            hintObject.SetActive(show);
            Debug.Log("Hint " + (show ? "shown" : "hidden"));
        }
    }

    void OnDrawGizmos()
    {
        // ������������ � ���������
        if (teleportDestination != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, teleportDestination.position);
            Gizmos.DrawWireSphere(teleportDestination.position, 0.5f);
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, GetComponent<Collider2D>().bounds.extents.x);
    }
}