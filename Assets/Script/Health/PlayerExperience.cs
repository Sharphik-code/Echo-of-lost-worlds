using UnityEngine;
using UnityEngine.UI;

public class PlayerExperience : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int expToNextLevel = 100;

    [Header("UI References")]
    [SerializeField] private Text levelText;
    [SerializeField] private Text expText;
    [SerializeField] private Text bonePointsText;

    // Публичное свойство для доступа к костяным очкам
    public int BonePoints { get; private set; }

    private void Start()
    {
        UpdateUI();
    }

    // Метод для добавления опыта
    public void AddExperience(int amount)
    {
        currentExp += amount;
        CheckLevelUp();
        UpdateUI();
    }

    // Метод для проверки повышения уровня
    private void CheckLevelUp()
    {
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            currentLevel++;
            BonePoints++; // Даем 1 костяной очко за уровень
            expToNextLevel = CalculateExpForNextLevel();
        }
    }

    // Метод для траты костяных очков (единственная версия)
    public bool SpendBonePoints(int amount)
    {
        if (BonePoints >= amount)
        {
            BonePoints -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    // Формула расчета опыта для следующего уровня
    private int CalculateExpForNextLevel()
    {
        return 50 + ((currentLevel-1) * 50);
    }

    // Обновление интерфейса
    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = $"Level: {currentLevel}";

        if (expText != null)
            expText.text = $"EXP: {currentExp}/{expToNextLevel}";

        if (bonePointsText != null)
            bonePointsText.text = $"Bones: {BonePoints}";
    }
    
}