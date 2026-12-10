using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    [Header("Camera")]
    public float mouseSensitivity = 100f;
    public Transform cameraTransform; // Дочерняя камера

    private CharacterController characterController;
    private Vector3 velocity;
    private float xRotation = 0f;
    public GameObject Player;
    public bool zov = true;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked; // Курсор в центре
        Cursor.visible = false; // Скрыть курсор
    }

    void Update()
    {
        // === Вращение камеры (мышь) ===
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Чтоб не переворачивалась

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // Наклон вверх-вниз
        transform.Rotate(Vector3.up * mouseX); // Поворот игрока влево-вправо

        // === Движение (WASD) ===
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Двигаем относительно поворота игрока
        Vector3 move = (transform.right * x) + (transform.forward * z);
        characterController.Move(move * moveSpeed * Time.deltaTime);

        if (transform.position.y >= -7.8)
            zov = false;
        if (transform.position.y < -7.8)
            zov = true;

        // === Гравитация и прыжок ===
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Фикс "залипания" на земле
        }

        if (Input.GetButtonDown("Jump") && zov)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}