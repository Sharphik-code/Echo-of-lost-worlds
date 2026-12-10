using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [System.Serializable]
    public class Achievement
    {
        public string title;
        public string description;
        public Sprite icon; // Добавили иконку
        public bool isUnlocked;
        [HideInInspector] public int id; // Автоматически назначается
    }

    public Achievement[] achievements;

    [Header("UI References")]
    public GameObject achievementPopup; // Префаб всплывающего уведомления
    public Transform popupParent; // Где спавнить уведомления
    public GameObject achievementMenu; // Окно со списком всех достижений
    public Transform achievementsContainer; // Контейнер для списка
    public GameObject achievementPrefab; // Префаб элемента списка

    private const string SaveKey = "AchievementsData";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Назначаем ID автоматически
            for (int i = 0; i < achievements.Length; i++)
            {
                achievements[i].id = i;
            }

            LoadAchievements();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UnlockAchievement(int achievementId)
    {
        if (achievementId >= 0 && achievementId < achievements.Length)
        {
            if (!achievements[achievementId].isUnlocked)
            {
                achievements[achievementId].isUnlocked = true;
                ShowAchievementPopup(achievementId);
                SaveAchievements();
            }
        }
    }

    private void ShowAchievementPopup(int id)
    {
        if (achievementPopup == null || popupParent == null) return;

        GameObject popup = Instantiate(achievementPopup, popupParent);
        AchievementPopup popupScript = popup.GetComponent<AchievementPopup>();

        if (popupScript != null)
        {
            popupScript.Setup(achievements[id]);
        }

        Destroy(popup, 3f); // Автоудаление через 3 секунды
    }

    public void ToggleAchievementMenu()
    {
        if (achievementMenu == null) return;

        achievementMenu.SetActive(!achievementMenu.activeSelf);

        if (achievementMenu.activeSelf)
        {
            UpdateAchievementsUI();
        }
    }

    private void UpdateAchievementsUI()
    {
        // Очищаем контейнер
        foreach (Transform child in achievementsContainer)
        {
            Destroy(child.gameObject);
        }

        // Заполняем заново
        foreach (var achievement in achievements)
        {
            GameObject item = Instantiate(achievementPrefab, achievementsContainer);
            AchievementItem itemScript = item.GetComponent<AchievementItem>();

            if (itemScript != null)
            {
                itemScript.Setup(achievement);
            }
        }
    }

    private void SaveAchievements()
    {
        bool[] unlockedStatuses = new bool[achievements.Length];
        for (int i = 0; i < achievements.Length; i++)
        {
            unlockedStatuses[i] = achievements[i].isUnlocked;
        }

        string saveData = string.Join(";", Array.ConvertAll(unlockedStatuses, x => x ? "1" : "0"));
        PlayerPrefs.SetString(SaveKey, saveData);
        PlayerPrefs.Save();
    }

    private void LoadAchievements()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string saveData = PlayerPrefs.GetString(SaveKey);
            string[] unlockedStatuses = saveData.Split(';');

            for (int i = 0; i < achievements.Length && i < unlockedStatuses.Length; i++)
            {
                achievements[i].isUnlocked = unlockedStatuses[i] == "1";
            }
        }
    }

    // Для дебага - сброс всех достижений
    public void ResetAllAchievements()
    {
        foreach (var achievement in achievements)
        {
            achievement.isUnlocked = false;
        }
        SaveAchievements();
    }
}