using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthHelp : MonoBehaviour
{
    public HealthSystem playerHealth;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void TakeDamage(float damage1, GameObject gameObject1)
    {
        playerHealth.TakeDamage(damage1, gameObject1);
    }
}
