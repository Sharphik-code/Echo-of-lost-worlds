using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneReturnDestroyer : MonoBehaviour
{
    [Header("���������")]
    [SerializeField] private GameObject[] objectsToDestroy;
    [SerializeField] private string sceneSaveKey = "SceneVisit_";
    [SerializeField] public Rand rand;
    private string currentSceneKey;

    public GameObject NastPlayer;
    public GameObject FakePlayer;

    public GameObject Dial;
    public HealthSystem HS;
    private void Start()
    {
        if (ShopBool.Shop == 0)
            rand.Krutit();
        if (ShopBool.Shop == 1)
        {
            currentSceneKey = sceneSaveKey + SceneManager.GetActiveScene().name;

            // �������� ������� ���������� ��������� ��� ����������
            int visitCount = PlayerPrefs.GetInt(currentSceneKey, 0);

            // ���� ��� ���� ����� - ������� �������
            if (visitCount > 0)
            {
                DestroyMarkedObjects();
            }
            NastPlayer.GetComponent<BoxCollider2D>().enabled = true;
            NastPlayer.GetComponent<SpriteRenderer>().enabled = true;

            FakePlayer.SetActive(false);
            Dial.SetActive(true);
            MoneyText.Coins = 0;

            // ����������� ������� ����� ��������
            PlayerPrefs.SetInt(currentSceneKey, visitCount + 1);
            PlayerPrefs.Save();
            HS.AddFood(10);
        }
    }

    private void DestroyMarkedObjects()
    {
        foreach (GameObject obj in objectsToDestroy)
        {
            if (obj != null)
            {
                Debug.Log($"������� ������: {obj.name}");
                Destroy(obj);
                // ��� ������������ ����������� � ���������:
#if UNITY_EDITOR
                if(Application.isPlaying)
                    DestroyImmediate(obj);
#endif
            }
        }
    }

    // ��� ������� � ���������

}