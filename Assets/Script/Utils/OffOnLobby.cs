using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OffOnLobby : MonoBehaviour
{
    public bool Trig = true;
    public GameObject Ob;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ob.GetComponent<BoxCollider2D>().enabled = false;
        if (Trig)
            Ob.GetComponent<BoxCollider2D>().enabled = true;

    }
    public void OffTrig()
    {
        Trig = false;
    }
}
