using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobbyStart : MonoBehaviour
{
    public GameObject NastPlayer;
    public GameObject dial;
    public GameObject FakePlayer;

    public void Lobby()
    {
        //NastPlayer.GetComponent<TopDownCharacterController>().enabled = true;  
        NastPlayer.GetComponent<BoxCollider2D>().enabled = true;
        NastPlayer.GetComponent<SpriteRenderer>().enabled = true;
        NastPlayer.GetComponent<TopDownCharacterController>().enabled = true;
	NastPlayer.GetComponent<Directional2DShadow>().enabled = true;
        FakePlayer.SetActive(false);
        dial.SetActive(false);
    }

    void Update()
    {
        
    }
}
