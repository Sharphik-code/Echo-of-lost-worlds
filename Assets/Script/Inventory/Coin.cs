using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject effect;

    //[SerializeField]private AudioSource CoinSound;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
	        //Instantiate(effect, transform.position, Quaternion.identity);
            //CoinSound.Play();
            MoneyText.Coins += 1;
            Destroy(gameObject);
        }
    }
}