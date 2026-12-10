using UnityEngine;

[CreateAssetMenu(menuName = "Farming/Plant Data")]
public class PlantData : ScriptableObject
{
    [Header("Plant Info")]
    public string plantName;

    [Header("Required Seed Item")]
    public GameObject requiredSeedItem;

    [Header("Plant Prefab")]
    public GameObject plantPrefab;

    [Header("Growth Sprites (6 stages)")]
    public Sprite[] growthStages = new Sprite[6];

    [Header("Growth Settings")]
    public float minutesPerStage = 1f;
}
