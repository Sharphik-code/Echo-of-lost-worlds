using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Настройки")]
    public bool enableAutoSave = true;
    public float autoSaveInterval = 120f;

    private float lastSaveTime;

    public static int CurrentSlot { get; private set; } = 1;
    private const string SLOT_PREF_KEY = "CurrentSaveSlot";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            if (PlayerPrefs.HasKey(SLOT_PREF_KEY))
                CurrentSlot = Mathf.Clamp(PlayerPrefs.GetInt(SLOT_PREF_KEY), 1, 4);
            else
                CurrentSlot = 1;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadGame();
        lastSaveTime = Time.time;
    }

    public static void SetCurrentSlot(int newSlot)
    {
        if (newSlot < 1 || newSlot > 4) return;
        CurrentSlot = newSlot;
        PlayerPrefs.SetInt(SLOT_PREF_KEY, CurrentSlot);
        PlayerPrefs.Save();
        if (Instance != null)
            Instance.LoadGame();
    }

    public void SaveGame()
    {
        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        if (inventory != null) inventory.SaveInventory(CurrentSlot);

        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null) playerStats.SaveStats();

        ProgressManager.SetLastScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, CurrentSlot);
        PlayerPrefs.SetString($"LastPlayed_slot{CurrentSlot}", System.DateTime.Now.ToString("o"));
        PlayerPrefs.Save();

        Debug.Log($"Игра сохранена в слот {CurrentSlot}");
    }

    public void LoadGame()
    {
        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        if (inventory != null) inventory.LoadInventory(CurrentSlot);

        MoneyText.ReloadFromSlot();
        MoneyText1.ReloadFromSlot();

        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null) playerStats.LoadStats();

        HealthSystem.ReloadFromSlot();

        // Сброс мутаций (временных статических бонусов)
        UndertaleStyleSwordAttack.ResetMutationStats();
        // Если в TopDownCharacterController есть статические поля, сбросьте их здесь
        // TopDownCharacterController.ResetMutationStats(); // если реализовано

        Debug.Log($"Игра загружена из слота {CurrentSlot}");
    }

    public void DeleteSlot(int slot)
    {
        PlayerPrefs.DeleteKey($"money_slot{slot}");
        PlayerPrefs.DeleteKey($"money2_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerParticles_{slot}");
        PlayerPrefs.DeleteKey($"RegenLevel_{slot}");
        PlayerPrefs.DeleteKey($"StrengthLevel_{slot}");
        PlayerPrefs.DeleteKey($"AgilityLevel_{slot}");
        PlayerPrefs.DeleteKey($"EnduranceLevel_{slot}");
        PlayerPrefs.DeleteKey($"LastScene_slot{slot}");
        PlayerPrefs.DeleteKey($"LastPlayed_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerFood_slot{slot}");
        PlayerPrefs.DeleteKey($"SpawnPointIndex_slot{slot}");

        // Ключи позиции
        PlayerPrefs.DeleteKey($"PlayerPosX_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerPosY_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerPosZ_slot{slot}");

        if (slot == CurrentSlot)
            LoadGame();

        Debug.Log($"Слот {slot} очищен");
    }

    public void DeleteAllSaves()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Все сохранения удалены");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void OnApplicationQuit()
    {
        if (enableAutoSave)
        {
            //SaveGame();
        }
    }
}