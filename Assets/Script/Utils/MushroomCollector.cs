using UnityEngine;
using UnityEngine.SceneManagement;

public class MushroomCollector : MonoBehaviour
{
    [Header("���������")]
    public float pickupDistance = 1.5f;
    public KeyCode interactKey = KeyCode.E;
    public int nextSceneIndex = 2; // ����� ����� ������ �����

    [Header("���������")]
    public GameObject hintUI;
    public string hintText = "������� E ����� ������� ����";

    private GameObject[] mushrooms;
    private GameObject nearestMushroom;
    private bool canPickup = false;
    private int totalMushrooms;
    private int collectedMushrooms;
    public InventorySystem inventorySystem;

    void Start()
    {
        mushrooms = GameObject.FindGameObjectsWithTag("Mushroom");
        totalMushrooms = mushrooms.Length;
        collectedMushrooms = 0;

        if (hintUI != null)
        {
            hintUI.SetActive(false);
        }
        else
        {
            Debug.LogError("Hint UI �� ��������!");
        }
    }

    void Update()
    {
        if (mushrooms == null || mushrooms.Length == 0) return;

        FindNearestMushroom();

        if (canPickup && Input.GetKeyDown(interactKey))
        {
            CollectMushroom();
        }
    }

    void FindNearestMushroom()
    {
        float minDistance = Mathf.Infinity;
        nearestMushroom = null;

        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom == null) continue;

            float distance = Vector3.Distance(transform.position, mushroom.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestMushroom = mushroom;
            }
        }

        if (nearestMushroom != null && minDistance <= pickupDistance)
        {
            canPickup = true;
            if (hintUI != null)
            {
                hintUI.SetActive(true);
                // ��������� ������� ���������
                hintUI.transform.position = nearestMushroom.transform.position + Vector3.up * 0.5f;
            }
        }
        else
        {
            canPickup = false;
            if (hintUI != null) hintUI.SetActive(false);
        }
    }

    void CollectMushroom()
    {
        if (nearestMushroom != null)
        {
            // ������������� ������
            Destroy(nearestMushroom);

            collectedMushrooms++;
            Debug.Log($"������ ���� {collectedMushrooms}/{totalMushrooms}");

            if (hintUI != null) hintUI.SetActive(false);

            // ��������� ��� �� �������
            if (collectedMushrooms >= totalMushrooms)
            {
                LoadNextScene();
            }
        }
    }

    void LoadNextScene()
    {
        Debug.Log($"��� ����� �������! �������� ����� #{nextSceneIndex}");

        if (nextSceneIndex >= 0 && nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            inventorySystem.SaveInventory();
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogError($"�������� ������ �����: {nextSceneIndex}");
            Debug.Log($"�������� ����: {SceneManager.sceneCountInBuildSettings}");
        }
    }
}