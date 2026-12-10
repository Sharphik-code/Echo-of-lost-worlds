using UnityEngine;

public class InteractableObjectTable : MonoBehaviour
{
    [Header("Settings")]
    public GameObject interactionCanvas;   // Canvas, который нужно открыть
    public KeyCode interactionKey = KeyCode.E;
    public float interactionRadius = 2f;   // Радиус взаимодействия (опционально, если используете коллайдер)

    private bool playerInRange = false;
    private GameObject player;
    private bool isCanvasOpen = false;

    public GameObject POD;

    private void Start()
    {
        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            POD.SetActive(true);
            playerInRange = true;
            player = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            POD.SetActive(false);
            playerInRange = false;
            player = null;
            if (isCanvasOpen)
                CloseCanvas();
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactionKey))
        {
            if (isCanvasOpen)
                CloseCanvas();
            else
                OpenCanvas();
        }
    }

    private void OpenCanvas()
    {
        if (interactionCanvas != null)
        {
            interactionCanvas.SetActive(true);
            isCanvasOpen = true;

            // При необходимости заблокировать управление игроком
            // player.GetComponent<TopDownCharacterController>()?.SetInputEnabled(false);
        }
    }

    private void CloseCanvas()
    {
        if (interactionCanvas != null)
        {
            interactionCanvas.SetActive(false);
            isCanvasOpen = false;

            // Разблокировать управление
            // player.GetComponent<TopDownCharacterController>()?.SetInputEnabled(true);
        }
    }
}