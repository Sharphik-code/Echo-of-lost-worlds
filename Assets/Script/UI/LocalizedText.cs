using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _key; // Ключ из JSON (например, "play_button")

    private void Start()
    {
        UpdateText();
    }

    public void UpdateText(string language = null)
    {
        if (string.IsNullOrEmpty(language))
        {
            language = PlayerPrefs.GetString("Language", "en"); // По умолчанию английский
        }

        Text textComponent = GetComponent<Text>();
        if (textComponent != null)
        {
            textComponent.text = LocalizationManager.Instance.GetText(_key, language);
        }
    }
}