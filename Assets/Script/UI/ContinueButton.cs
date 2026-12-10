using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ContinueButton : MonoBehaviour
{
    private Button button;
    public GameObject objectToToggle;
    public string lastScene;
    public AudioSource AS;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(LoadLastVisitedScene);
    }

    private void LoadLastVisitedScene()
    {
        // Получаем последнюю сцену для текущего слота
        lastScene = ProgressManager.GetLastScene();
        AS.Play();
        StartCoroutine(TransitionWithAnimation());
    }

    private IEnumerator TransitionWithAnimation()
    {
        if (objectToToggle != null)
        {
            objectToToggle.SetActive(true);
            Debug.Log("Объект " + objectToToggle.name + " включён");
            yield return new WaitForSeconds(1.6666667f);
        }
        SceneManager.LoadScene(lastScene);
        Debug.Log("Переход на сцену: " + lastScene);
    }
}