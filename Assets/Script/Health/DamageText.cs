using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageText : MonoBehaviour
{
    public Text text;
    public float moveSpeed = 2f;
    public float fadeSpeed = 2f;
    public float lifeTime = 1f;

    private float timer;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        timer = 0f;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        timer += Time.deltaTime;
        
        // Движение вверх
        transform.position = startPosition + Vector3.up * timer * moveSpeed;
        
        // Постепенное исчезновение
        float alpha = 1f - (timer / lifeTime);
        text.color = new Color(text.color.r, text.color.g, text.color.b, alpha);
    }

    public void SetDamage(float damage)
    {
        text.text = damage.ToString();
    }
}