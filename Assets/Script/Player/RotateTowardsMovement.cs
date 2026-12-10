using UnityEngine;

public class RotateTowardsMovement : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f; // Скорость поворота
    [SerializeField] private Rigidbody2D rb; // Ссылка на Rigidbody2D (для 2D)
    // Для 3D используйте Rigidbody вместо Rigidbody2D

    private void Update()
    {
        if (rb.linearVelocity.magnitude > 0.1f) // Если объект движется
        {
            // Получаем направление движения
            Vector2 moveDirection = rb.linearVelocity.normalized;
            
            // Вычисляем угол поворота (в градусах)
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg - 90f;
            // Вычитаем 90 градусов, так как текстура изначально повернута вверх
            
            // Создаем кватернион для поворота
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
            
            // Плавно поворачиваем объект
            transform.rotation = Quaternion.Slerp(
                transform.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );
        }
    }
}