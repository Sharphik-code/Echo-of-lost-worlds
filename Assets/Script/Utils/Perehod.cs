using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Perehod : MonoBehaviour
{
    public int Sc;
    public string Num;
    public GameObject HealthSystem;
    public GameObject objectToToggle;
    public AudioSource AS;
    public InventorySystem inventorySystem;

    public void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.tag == Num)
        {
            StartCoroutine(TransitionWithAnimation());
        }
        if (other.gameObject.tag == "Vrag")
        {
            Debug.Log("p");
            HealthSystem.GetComponent<HealthSystem>().TakeDamage(5f);
            //anim.SetTrigger("damage");
            //camAnim.SetTrigger("damage2");

        }
        if (other.gameObject.tag == "Vrag1")
        {
            Debug.Log("p");
            HealthSystem.GetComponent<HealthSystem>().TakeDamage(20f);
            //anim.SetTrigger("damage");
            //camAnim.SetTrigger("damage2");

        }
        
    }
    private IEnumerator TransitionWithAnimation()
    {
        if (inventorySystem == null)
            Debug.Log("НЕТ inventorySystem!!!");
        else if (objectToToggle != null)
            inventorySystem.SaveInventory();
        // Активируем анимацию перед переходом
        if (objectToToggle != null)
        {
            AS.Play();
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
