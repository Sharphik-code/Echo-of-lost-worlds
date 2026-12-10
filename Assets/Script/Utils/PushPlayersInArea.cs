using UnityEngine;

public class PushPlayersInArea : MonoBehaviour
{
    public enum PushDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    [SerializeField] private PushDirection pushDirection = PushDirection.Up; // Направление толчка
    [SerializeField] private float pushForce = 5f; // Сила толчка
    [SerializeField] private Vector3 areaCenter; // Центр области
    [SerializeField] private Vector3 areaSize = Vector3.one; // Размеры области (Box)

    private Vector3 _calculatedDirection; // Рассчитанное направление

    private void Update()
    {
        // Находим все объекты с тегом "Player"
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject player in players)
        {
            // Проверяем, находится ли игрок в зоне
            if (IsInArea(player.transform.position))
            {
                // Получаем направление толчка
                _calculatedDirection = GetDirectionVector();

                // Применяем силу
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(_calculatedDirection * pushForce, ForceMode.Force);
                }
                else // Если нет Rigidbody, двигаем через трансформ
                {
                    player.transform.Translate(_calculatedDirection * pushForce * Time.deltaTime);
                }
            }
        }
    }

    // Возвращает вектор направления в зависимости от выбранного PushDirection
    private Vector3 GetDirectionVector()
    {
        switch (pushDirection)
        {
            case PushDirection.Up:
                return Vector3.up;
            case PushDirection.Down:
                return Vector3.down;
            case PushDirection.Left:
                return Vector3.left;
            case PushDirection.Right:
                return Vector3.right;
            default:
                return Vector3.zero;
        }
    }

    // Проверяет, находится ли точка внутри области
    private bool IsInArea(Vector3 position)
    {
        Vector3 min = areaCenter - areaSize / 2;
        Vector3 max = areaCenter + areaSize / 2;

        return position.x >= min.x && position.x <= max.x &&
               position.y >= min.y && position.y <= max.y &&
               position.z >= min.z && position.z <= max.z;
    }

    // Визуализация области в редакторе (для отладки)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.5f);
        Gizmos.DrawCube(areaCenter, areaSize);
    }
}