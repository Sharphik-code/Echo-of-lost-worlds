using UnityEngine;
using UnityEngine.UI;

public class ObjectInteraction : MonoBehaviour
{
    [Header("��������� ��������������")]
    public KeyCode interactKey = KeyCode.E;
    public int woodCost = 3;
    public int oreCost = 1;

    [Header("���������� ��������")]
    public GameObject tooltipUI;
    public Sprite upgradedSprite; 
    public GameObject linkedPanel; 

    private SpriteRenderer spriteRenderer;
    private bool isUpgraded = false;
    private bool playerInRange = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        HideTooltip();
        if (linkedPanel != null) linkedPanel.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && !isUpgraded)
        {
            if (Input.GetKeyDown(interactKey))
            {
                TryUpgradeObject();
            }
        }

        // ���� �� ����������� �������
        if (isUpgraded && Input.GetMouseButtonDown(0))
        {
            CheckObjectClick();
        }
    }

    private void TryUpgradeObject()
    {
        // ��������� ������� ����� ResourceManager
        bool hasResources = ResourceManager.Instance.TryUseWood(woodCost) &&
                           ResourceManager.Instance.TryUseOre(oreCost);

        if (hasResources)
        {
            UpgradeObject();
            ResourceManager.Instance.AddOre(-1);
            ResourceManager.Instance.AddWood(-3);
        }
        else
        {
            Debug.Log($"����� {woodCost} ������ � {oreCost} ����!");
        }
    }

    private void UpgradeObject()
    {
        isUpgraded = true;
        HideTooltip();

        if (upgradedSprite != null)
        {
            spriteRenderer.sprite = upgradedSprite;
        }

        Debug.Log("������ �������!");
    }

    private void CheckObjectClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            TogglePanel();
        }
    }

    private void TogglePanel()
    {
        if (linkedPanel != null)
        {
            linkedPanel.SetActive(!linkedPanel.activeSelf);
        }
    }

    private void ShowTooltip()
    {
        if (tooltipUI != null) tooltipUI.SetActive(true);
    }

    private void HideTooltip()
    {
        if (tooltipUI != null) tooltipUI.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isUpgraded)
        {
            playerInRange = true;
            ShowTooltip();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            HideTooltip();
            if (linkedPanel != null) linkedPanel.SetActive(false);
        }
    }
}