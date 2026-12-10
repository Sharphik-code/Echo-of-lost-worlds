using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Скорости")]
    public float moveSpeed = 30f;
    public float fastMoveSpeed = 50f;
    public float zoomSpeed = 30f;
    public float rotationSpeed = 100f;

    [Header("Ограничения")]
    public float minY = 10f;
    public float maxY = 100f;
    public Vector2 boundsX = new Vector2(-200f, 200f);
    public Vector2 boundsZ = new Vector2(-200f, 200f);

    [Header("Чувствительность")]
    public float mouseSensitivity = 0.5f;
    public float edgeScrollSpeed = 20f;
    public float edgeScrollSize = 10f;

    private Vector3 lastMousePosition;
    private float currentSpeed;

    void Start()
    {
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        HandleSpeed();
        HandleMovement();
        HandleZoom();
        HandleMouseRotation();
        ClampCamera();
    }

    void HandleSpeed()
    {
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            currentSpeed = fastMoveSpeed;
        else
            currentSpeed = moveSpeed;
    }

    void HandleMovement()
    {
        Vector3 move = Vector3.zero;

        // Клавиатура
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            move += Vector3.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            move += Vector3.back;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            move += Vector3.right;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            move += Vector3.left;

        // Edge scrolling (движение к краю экрана)
        Vector3 mousePos = Input.mousePosition;
        if (mousePos.x < edgeScrollSize)
            move += Vector3.left;
        else if (mousePos.x > Screen.width - edgeScrollSize)
            move += Vector3.right;
        if (mousePos.y < edgeScrollSize)
            move += Vector3.back;
        else if (mousePos.y > Screen.height - edgeScrollSize)
            move += Vector3.forward;

        // Преобразуем движение в мировые координаты, но игнорируем наклон камеры
        move = Quaternion.Euler(0, transform.eulerAngles.y, 0) * move;

        // Движение вверх/вниз (Q/E)
        if (Input.GetKey(KeyCode.Q))
            move += Vector3.down;
        if (Input.GetKey(KeyCode.E))
            move += Vector3.up;

        // Нормализуем и применяем
        if (move.magnitude > 1)
            move.Normalize();

        transform.position += move * currentSpeed * Time.deltaTime;

        // Перетаскивание камеры правой кнопкой мыши
        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            Vector3 dragMove = new Vector3(-delta.x, 0, -delta.y) * mouseSensitivity * Time.deltaTime;
            // Драг-движение также должно учитывать только горизонтальный поворот
            dragMove = Quaternion.Euler(0, transform.eulerAngles.y, 0) * dragMove;
            transform.position += dragMove;
        }

        lastMousePosition = Input.mousePosition;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            // Двигаем камеру вперед/назад относительно ее взгляда, но ограничиваем по Y
            Vector3 zoom = transform.forward * scroll * zoomSpeed;
            // Проверяем, не выйдем ли за пределы по Y
            float newY = transform.position.y + zoom.y;
            if (newY >= minY && newY <= maxY)
            {
                transform.position += zoom;
            }
            else
            {
                // Если выходим за пределы, двигаем только по горизонтали
                zoom.y = 0;
                transform.position += zoom;
            }
        }
    }

    void HandleMouseRotation()
    {
        // Вращение при зажатой средней кнопке мыши
        if (Input.GetMouseButton(2))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            // Вращаем камеру
            transform.Rotate(Vector3.up, mouseX, Space.World);
            transform.Rotate(Vector3.left, mouseY, Space.Self);

            // Ограничиваем угол наклона
            Vector3 angles = transform.eulerAngles;
            angles.x = Mathf.Clamp(angles.x > 180 ? angles.x - 360 : angles.x, -80, 80);
            angles.z = 0;
            transform.eulerAngles = angles;
        }

        // Сброс вращения на R
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.rotation = Quaternion.Euler(45, transform.eulerAngles.y, 0);
        }
    }

    void ClampCamera()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, boundsX.x, boundsX.y);
        pos.z = Mathf.Clamp(pos.z, boundsZ.x, boundsZ.y);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    // Вспомогательный метод для плавного перемещения
    public void FocusOnPosition(Vector3 position, float height = 50f)
    {
        Vector3 targetPos = new Vector3(position.x, height, position.z - height / Mathf.Tan(45f * Mathf.Deg2Rad));
        transform.position = targetPos;
        transform.rotation = Quaternion.Euler(45, 0, 0);
    }
}