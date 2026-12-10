using UnityEngine;

public class BossActivationTrigger : MonoBehaviour
{
    [SerializeField] private BossControllerChess boss; // —сылка на босса в инспекторе
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!activated && other.CompareTag("Player"))
        {
            activated = true;
            boss.Activate(); // јктивируем босса
        }
    }
}