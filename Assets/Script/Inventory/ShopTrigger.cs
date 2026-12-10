using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ShopTrigger : MonoBehaviour
{
    // ������ �� UI ��������
    public GameObject shopPanel; // ������ ��������
    public Button buyButton5;    // ������ ������� �� 5 �����
    public Button buyButton10;   // ������ ������� �� 10 �����
    public Button closeButton;   // ������ ��������

    // ����� ��� ���������
    public int sceneFor5Coins = 2;  // ����� ����� ��� ������� �� 5 �����
    public int sceneFor10Coins = 3; // ����� ����� ��� ������� �� 10 �����

    // ����� ��� ��������� ������� (������ ��������� � targetSceneForPortal �� RandomSceneButton)
    public string portalTargetScene5 = "";  // ����� ��� ��������� ������� ��� ������� �� 5 �����
    public string portalTargetScene10 = ""; // ����� ��� ��������� ������� ��� ������� �� 10 �����

    // ������� �������� �������� (��� � Perehod)
    public GameObject objectToToggle; // ������ � ��������� ��������
    public AudioSource AS; // ������������� ��� ����� ��������
    public InventorySystem inventorySystem; // ������� ��������� (���� ����)

    // ��� �������� �����
    private Text priceText5;
    private Text priceText10;

    // ����������� ���������� ��� �������� ������� ����� ������� (���������� RandomSceneButton)
    private static string lastPortalTargetScene;

    public void Start()
    {
        // ��������� ����������� ������
        if (buyButton5 != null)
            buyButton5.onClick.AddListener(() => TryBuy(5, sceneFor5Coins, portalTargetScene5));

        if (buyButton10 != null)
            buyButton10.onClick.AddListener(() => TryBuy(10, sceneFor10Coins, portalTargetScene10));

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseShop);

        // ������� ������ ���
        if (buyButton5 != null)
            priceText5 = buyButton5.GetComponentInChildren<Text>();

        if (buyButton10 != null)
            priceText10 = buyButton10.GetComponentInChildren<Text>();

        // �������� ������ ��� ������
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    public void Update()
    {
        // ��������� ��������� ������ � ����������� �� ���������� �����
        UpdateButtonsState();
    }

    // ���������� ��� ������� �� ������ (����� Collider �� �������)
    public void OnMouseDown()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
            UpdateButtonsState();
        }
    }

    // ���������� ��������� ������ (��������/����������)
    private void UpdateButtonsState()
    {
        if (buyButton5 != null)
        {
            bool canBuy5 = MoneyText.Coins >= 5;
            buyButton5.interactable = canBuy5;

            // ������ ���� ������ � ����������� �� ����������� �������
            if (priceText5 != null)
                priceText5.color = canBuy5 ? Color.white : Color.gray;
        }

        if (buyButton10 != null)
        {
            bool canBuy10 = MoneyText.Coins >= 10;
            buyButton10.interactable = canBuy10;

            if (priceText10 != null)
                priceText10.color = canBuy10 ? Color.white : Color.gray;
        }
    }

    // ������� ������� � ����������� ����� ��� ��������� �������
    private void TryBuy(int price, int sceneId, string portalScene)
    {
        if (MoneyText.Coins >= price)
        {
            // �������� ������
            MoneyText.Coins -= price;
            PlayerPrefs.SetInt("money", MoneyText.Coins);

            // ��������� ������� ����� ��� ������� (���������� RandomSceneButton)
            if (!string.IsNullOrEmpty(portalScene))
            {
                lastPortalTargetScene = portalScene;
                Debug.Log("��������� ����� ��� ��������� �������: " + portalScene);
            }

            // ��������� ������� �� �����
            StartCoroutine(TransitionWithAnimation(sceneId));
        }
        else
        {
            Debug.Log("������������ �����!");
            // ����� �������� ���� ��� �������� ������
        }
    }

    // �������� ��������
    private void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    // �������� �������� � ��������� (���������� Perehod)
    private IEnumerator TransitionWithAnimation(int sceneId)
    {
        // ��������� ��������� ���� ���� ������� ���������
        if (inventorySystem != null && objectToToggle != null)
            inventorySystem.SaveInventory();

        // ���������� �������� ����� ���������
        if (objectToToggle != null)
        {
            if (AS != null)
                AS.Play();

            objectToToggle.SetActive(true);

            // ���� ��������� ����� (��� � ������������ ����)
            yield return new WaitForSeconds(1.6666667f);
        }

        // ��������� �� �����
        SceneManager.LoadScene(sceneId);
        Debug.Log("������� �� �����: " + sceneId);
    }

    // ����������� ����� ��� ��������� ������� ����� ������� (���������� RandomSceneButton)
    public static string GetPortalTargetScene()
    {
        return lastPortalTargetScene;
    }

    // ����� ��� ������� ����������� ����� (�����������)
    public static void ClearPortalTargetScene()
    {
        lastPortalTargetScene = null;
    }
    /*void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CloseShop();
        }
    }*/
}