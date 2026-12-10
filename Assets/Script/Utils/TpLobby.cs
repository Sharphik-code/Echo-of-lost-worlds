using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpLobby : MonoBehaviour
{
    public GameObject ObTelep;
    public GameObject Player;
    public GameObject Dial;
    // Start is called before the first frame update
    void Start()
    {
        if (HealthSystem.CurrentFoodPub != 0f)
        {
            Player.transform.position = ObTelep.transform.position;
            Dial.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
