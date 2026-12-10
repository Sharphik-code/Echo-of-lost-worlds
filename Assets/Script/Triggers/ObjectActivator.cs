using UnityEngine;
using System.Collections.Generic;

public class ObjectActivator : MonoBehaviour
{
    [System.Serializable]
    public class ActivationPair
    {
        public string key;
        public GameObject target;
    }

    public List<ActivationPair> activationPairs = new List<ActivationPair>();

    private void Update()
    {
        foreach (var pair in activationPairs)
        {
            if (pair.target != null)
            {
                // Получаем состояние из GameStateManager
                bool isActive = GameStateManager.GetState(pair.key, false);
                pair.target.SetActive(isActive);
            }
        }
    }
}