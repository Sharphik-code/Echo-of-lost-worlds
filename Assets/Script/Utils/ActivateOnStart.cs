using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ActivateOnStart : MonoBehaviour
{
    [SerializeField] private string _keyToActivate = "default_key";
    [SerializeField] private bool _resetOnStart = false;
    public GameObject DIALLL;

    private void Start()
    {
        if (_resetOnStart)
        {
            PlayerPrefs.DeleteKey(_keyToActivate);
            GameStateManager.SetState(_keyToActivate, false);
        }

        bool shouldActivate = GameStateManager.GetState(_keyToActivate, true);
        GameStateManager.SetState(_keyToActivate, shouldActivate);
        
        StartCoroutine(LOLDIAL());
    }
    private IEnumerator LOLDIAL()
    {
        yield return new WaitForSeconds(0.007f);
        DIALLL.SetActive(false);
    }
}