using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretChanc : MonoBehaviour
{
    public GameObject Secret;
    public GameObject NoSecret;
    public int Chanc = 2;

    // Start is called before the first frame update
    void Start()
    {
        int RI = Random.Range(1, Chanc + 1);
        if (RI == 1)
            Secret.SetActive(true);
        else
            NoSecret.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
