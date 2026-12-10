using UnityEngine;
using UnityEngine.UI;

public class AchievementPopup : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private AnimationCurve animationCurve;

    private void Start()
    {
        StartCoroutine(AnimatePopup());
    }

    private System.Collections.IEnumerator AnimatePopup()
    {
        float timer = 0f;
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = Vector3.one;

        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / animationDuration);
            float curveProgress = animationCurve.Evaluate(progress);
            transform.localScale = Vector3.Lerp(startScale, endScale, curveProgress);
            yield return null;
        }
    }

    public void Setup(AchievementManager.Achievement achievement)
    {
        iconImage.sprite = achievement.icon;
        titleText.text = achievement.title;
        descriptionText.text = achievement.description;
    }
}