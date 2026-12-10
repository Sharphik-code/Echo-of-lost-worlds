using UnityEngine;
using UnityEngine.UI;

public class UpgradeButtonGLOB : MonoBehaviour
{
    public PlayerStats playerStats;
    public enum StatType { Regeneration, Strength, Agility, Endurance }
    public StatType statType;

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (playerStats != null)
        {
            playerStats.OnStatsChanged += UpdateInteractable;
            UpdateInteractable();
        }
    }

    void OnDestroy()
    {
        if (playerStats != null)
            playerStats.OnStatsChanged -= UpdateInteractable;
    }

    void UpdateInteractable()
    {
        if (button == null || playerStats == null) return;
        switch (statType)
        {
            case StatType.Regeneration:
                button.interactable = playerStats.CanUpgradeRegeneration;
                break;
            case StatType.Strength:
                button.interactable = playerStats.CanUpgradeStrength;
                break;
            case StatType.Agility:
                button.interactable = playerStats.CanUpgradeAgility;
                break;
            case StatType.Endurance:
                button.interactable = playerStats.CanUpgradeEndurance;
                break;
        }
    }
}