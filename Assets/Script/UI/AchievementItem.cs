using UnityEngine;
using UnityEngine.UI;

public class AchievementItem : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private GameObject lockedOverlay;
    [SerializeField] private Image progressFill; // ≈сли нужно прогрессивное достижение

    public void Setup(AchievementManager.Achievement achievement)
    {
        iconImage.sprite = achievement.icon;
        titleText.text = achievement.title;
        descriptionText.text = achievement.description;

        lockedOverlay.SetActive(!achievement.isUnlocked);
        iconImage.color = achievement.isUnlocked ? Color.white : new Color(0.5f, 0.5f, 0.5f);
    }
}