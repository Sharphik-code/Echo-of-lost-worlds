using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CAMHELP : MonoBehaviour
{
        public Animator Anim;
        public Animator AnimBOSS;
        public TopDownCharacterController TDCC;
        public BossControllerSke BCS;
        public NPCHealthDisplay NHD;
    // Start is called before the first frame update
    void Start()
    {
        StartBoss();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartBoss()
    {
        Anim.enabled = true;
        TDCC.StopMovement();
        //TDCC.enabled = false;
        AnimBOSS.SetTrigger("Start");
        StartCoroutine(StartBossNo());
    }
    public System.Collections.IEnumerator StartBossNo()
    {
        yield return new WaitForSeconds(10);
        Anim.enabled = false;
        //TDCC.enabled = true;
        BCS.StartBoss();
        NHD.enabled = true;
    }
}

