using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementDirectionDetector : MonoBehaviour
{
    private Vector3 previousPosition;
    private bool isMovingRight;

    void Start()
    {
        previousPosition = transform.position;
    }

    void Update()
    {
        Vector3 currentPosition = transform.position;
        float direction = currentPosition.x - previousPosition.x;

        if (direction > 0.001f) // Движение вправо
        {
            isMovingRight = true;
            transform.eulerAngles = new Vector3(0, 0, 0); // right
        }
        else if (direction < -0.001f) // Движение влево
        {
            isMovingRight = false;
            transform.eulerAngles = new Vector3(0, 180, 0); // left
        }

        previousPosition = currentPosition;
    }

    public bool IsMovingRight() => isMovingRight;
    public bool IsMovingLeft() => !isMovingRight;
}