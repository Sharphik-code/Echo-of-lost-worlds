using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtTarget2D : MonoBehaviour
{
    public Transform target;

    void Start()
    {
        // Вычисляем направление
        Vector2 direction = target.position - transform.position;

        // Вычисляем угол в градусах
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;

        // Применяем поворот (для 2D обычно вокруг оси Z)
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
