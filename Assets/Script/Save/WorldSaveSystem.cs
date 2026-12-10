using UnityEngine;

public class WorldSaveSystem : MonoBehaviour
{
    private const string WORLD_SAVE_KEY = "CurrentWorld";
    private const string FOOD_SAVE_KEY = "PlayerFood"; // ���� ��� ���������� ���
    public HealthSystem HS;
    public InventorySystem IS;
    public MoneyText MT;
    public MoneyText1 MT1;

    // ������� ��� � �������������� �����������
    public int CurrentWorld
    {
        get => PlayerPrefs.GetInt(WORLD_SAVE_KEY, 0);
        private set
        {
            PlayerPrefs.SetInt(WORLD_SAVE_KEY, value);
            PlayerPrefs.Save();

            // ���� ��� = 0, ������� ������ ���������� ���
            if (value == 0)
            {
                ResetFoodProgress();
                
            }
        }
    }

    // ���������� ����� ���
    public void SetWorld(int worldNumber)
    {
        CurrentWorld = worldNumber;
    }

    // ������� ������ �������� �� ���
    public void ResetFoodProgress()
    {
        PlayerPrefs.DeleteKey(FOOD_SAVE_KEY);
        PlayerPrefs.Save();
        Debug.Log("���������� ��� �������� (����������� ��� 0)");
        HS.DelFood();
    }

    // ��������� ������� ��� ��� ������
    private void Start()
    {
        Debug.Log($"������� ���: {CurrentWorld}");

        if (CurrentWorld == 0 && HealthSystem.CurrentFoodPub == 0)
        {
            Debug.Log("���� � ������� ���� - ���������� ��� �������");
            HS.DelFood();
            IS.ClearInventory();
            MT.MoneyClear();
            MT1.MoneyClear();
        }
    }
}