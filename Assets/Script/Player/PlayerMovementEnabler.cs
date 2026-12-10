using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementEnabler : MonoBehaviour
{
    [Header("Настройки")]
    public MonoBehaviour[] movementScripts; // Все скрипты передвижения
    public float enableDelay = 0.1f;       // Задержка перед включением

    private Rigidbody2D rb;
    private Vector2 storedVelocity;
    private bool wasKinematic;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    
}