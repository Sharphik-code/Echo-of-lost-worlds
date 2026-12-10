using UnityEngine;

public class MovementDetector2 : MonoBehaviour
{
    private bool isMovingRight = true;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        
        if (horizontal != 0)
        {
            isMovingRight = horizontal > 0;
            
            // Отзеркаливание через scale
            transform.localScale = new Vector3(
                isMovingRight ? originalScale.x : -originalScale.x,
                originalScale.y,
                originalScale.z
            );
        }
    }
}