using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    // Ресурсы
    public int stone = 0;
    public int ore = 0;
    public int wood = 0;
    public int stoneMasonry = 0; // Добавлена каменная кладка

    // UI элементы для отображения ресурсов
    [SerializeField] private Text stoneText;
    [SerializeField] private Text oreText;
    [SerializeField] private Text woodText;
    [SerializeField] private Text stoneMasonryText; // UI для каменной кладки

    public PlayerController PC;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateResourceUI();
    }

    public void Update()
    {
        PC.wood = wood;
        PC.stone = stone;
        PC.ironOre = ore;
        // Если нужно, можно добавить каменную кладку в PlayerController
        // PC.stoneMasonry = stoneMasonry;
    }

    // Обновление отображения ресурсов в UI
    private void UpdateResourceUI()
    {
        if (stoneText != null) stoneText.text = $"Камень: {stone}";
        if (oreText != null) oreText.text = $"Руда: {ore}";
        if (woodText != null) woodText.text = $"Дерево: {wood}";
        if (stoneMasonryText != null) stoneMasonryText.text = $"Каменная кладка: {stoneMasonry}";
    }

    // Методы для добавления ресурсов
    public void AddStone(int amount)
    {
        stone += amount;
        UpdateResourceUI();
    }

    public void AddOre(int amount)
    {
        ore += amount;
        UpdateResourceUI();
    }

    public void AddWood(int amount)
    {
        wood += amount;
        UpdateResourceUI();
    }

    // Добавлен метод для каменной кладки
    public void AddStoneMasonry(int amount)
    {
        stoneMasonry += amount;
        UpdateResourceUI();
    }

    // Методы для использования с проверкой наличия
    public bool TryUseStone(int amount)
    {
        if (stone >= amount)
        {
            stone -= amount; // Раскомментировано вычитание
            UpdateResourceUI();
            return true;
        }
        return false;
    }

    public bool TryUseOre(int amount)
    {
        if (ore >= amount)
        {
            ore -= amount; // Раскомментировано вычитание
            UpdateResourceUI();
            return true;
        }
        return false;
    }

    public bool TryUseWood(int amount)
    {
        if (wood >= amount)
        {
            wood -= amount; // Раскомментировано вычитание
            UpdateResourceUI();
            return true;
        }
        return false;
    }

    // Добавлен метод для использования каменной кладки
    public bool TryUseStoneMasonry(int amount)
    {
        if (stoneMasonry >= amount)
        {
            stoneMasonry -= amount;
            UpdateResourceUI();
            return true;
        }
        return false;
    }

    // Геттеры для получения текущего количества ресурсов
    public int GetStone() => stone;
    public int GetOre() => ore;
    public int GetWood() => wood;
    public int GetStoneMasonry() => stoneMasonry; // Геттер для каменной кладки

    // Методы для добавления по 1 единице (для кнопок)
    public void AddStone1()
    {
        stone += 1;
        UpdateResourceUI();
    }

    public void AddOre1()
    {
        ore += 1;
        UpdateResourceUI();
    }

    public void AddWood1()
    {
        wood += 1;
        UpdateResourceUI();
    }

    // Добавлен метод для каменной кладки
    public void AddStoneMasonry1()
    {
        stoneMasonry += 1;
        UpdateResourceUI();
    }
    public void CostAddStoneMasonry1(int amount)
    {
        if(stone >= amount)
        {
            stone -= amount;
            stoneMasonry += 1;
            UpdateResourceUI();
        }
    }
}