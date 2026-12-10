using System.Collections; // Добавлено это пространство имен
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class mario : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 5f;
    public float baseJumpForce = 8f;
    private float currentSpeed;
    private float currentJumpForce;

    [Header("Scaling")]
    public float scaleSpeed = 0.5f;
    public float minScale = 0.5f;
    public float maxScale = 2f;
    public float sizeEffectMultiplier = 0.5f;

    private Rigidbody2D rb;
    private Vector3 initialScale;

    [Header("Visuals")]
    public SpriteRenderer Player;
    public Sprite img1;
    public Sprite img2;
    public Sprite imgStop;
    public Animator anim;

    [Header("Movement Control")]
    public bool movementEnabled = true; // Флаг, разрешено ли движение

    void Update()
    {
        if (!movementEnabled) return; // Если движение отключено - выходим

        HandleScaling();

        float movement = Input.GetAxis("Horizontal");
        transform.position += new Vector3(movement, 0, 0) * currentSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.05f)
        {
            StartCoroutine(Play());
        }

        // Поворот персонажа
        float x = Input.GetAxis("Horizontal");
        if (x > 0) transform.eulerAngles = new Vector3(0, 0, 0);
        else if (x < 0) transform.eulerAngles = new Vector3(0, 180, 0);
    }

    // Метод для включения/выключения движения
    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        // Останавливаем физику, если движение отключено
        if (!enabled)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        Debug.Log("Движение " + (enabled ? "включено" : "отключено"));
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        initialScale = transform.localScale;
        UpdateMovementParameters();
    }


    void HandleScaling()
    {
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 newScale = transform.localScale + Vector3.one * scaleSpeed * Time.deltaTime;
            newScale = Vector3.Min(newScale, initialScale * maxScale);
            transform.localScale = newScale;
            UpdateMovementParameters();
        }
        else if (Input.GetKey(KeyCode.S))
        {
            Vector3 newScale = transform.localScale - Vector3.one * scaleSpeed * Time.deltaTime;
            newScale = Vector3.Max(newScale, initialScale * minScale);
            transform.localScale = newScale;
            UpdateMovementParameters();
        }
    }

    void UpdateMovementParameters()
    {
        float sizeFactor = Mathf.Lerp(0.75f, 1.25f,
            Mathf.InverseLerp(minScale, maxScale, transform.localScale.x / initialScale.x));

        currentSpeed = baseSpeed / sizeFactor;
        currentJumpForce = baseJumpForce * sizeFactor;
    }

    IEnumerator Play()
    {
        rb.AddForce(new Vector2(0, currentJumpForce), ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.5f);
    }
}