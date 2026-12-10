using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Open : MonoBehaviour
{
    public GameObject objectToToggle;
    public int Sc;
    public AudioSource AS;

    public void ChangeScenes(int numberScenes)
    {
        StartCoroutine(TransitionWithAnimation());
        Sc = numberScenes;
        AS.Play();
    }

    void Update()
    {
        
    }
    private IEnumerator TransitionWithAnimation()
    {
        // Активируем анимацию перед переходом
        if (objectToToggle != null)
        {
            objectToToggle.SetActive(true);
            Debug.Log("Объект " + objectToToggle.name + (true ? " включён" : " выключен"));
            // Ждем указанное время
        yield return new WaitForSeconds(1.6666667f);

        
        }
        // Переходим на сцену
        SceneManager.LoadScene(Sc);
        Debug.Log("Переход на сцену: " + Sc + "");
        
    }
}
