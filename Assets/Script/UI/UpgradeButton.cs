using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButton : MonoBehaviour
{
    [Header("References")]
    public Text weaponNameText;
    public Image weaponIcon;
    public Text levelText;
    public Button upgradeButton;

    public void Setup(string name, Sprite icon, string level, UnityEngine.Events.UnityAction onClick)
    {
        weaponNameText.text = name;
        weaponIcon.sprite = icon;
        levelText.text = "Lvl " + level;
        upgradeButton.onClick.AddListener(onClick);
    }
}