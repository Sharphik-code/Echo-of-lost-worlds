using UnityEngine;
using UnityEngine.UI; // или using TMPro; если TMP_Dropdown

public class LanguageDropdown : MonoBehaviour
{
    private void Start()
    {
        if (LanguageManager.Instance == null)
        {
            Debug.LogError("LanguageManager not found in scene.");
            return;
        }

        var dropdown = GetComponent<Dropdown>(); // uGUI
        if (dropdown != null)
        {
            LanguageManager.Instance.SetupDropdown(dropdown);
            return;
        }

        var tmpDropdown = GetComponent<TMPro.TMP_Dropdown>(); // TextMeshPro
        if (tmpDropdown != null)
        {
            LanguageManager.Instance.SetupDropdown(tmpDropdown);
            return;
        }

        Debug.LogError("No Dropdown component found on this GameObject.");
    }
}