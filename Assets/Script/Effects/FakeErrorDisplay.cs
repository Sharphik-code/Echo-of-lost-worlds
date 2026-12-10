using UnityEngine;

public class FakeErrorDisplay : MonoBehaviour
{
    private bool showError = false;
    private string errorMessage = "Это фейковая ошибка";

    void OnGUI()
    {
        if (showError)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 25, 200, 50), errorMessage);
        }
    }

    void Start()
    {
        // Вызовите функцию DisplayFakeError() для показа ошибки 
        DisplayFakeError();
    }

    public void DisplayFakeError()
    {
        showError = true;
    }
}
