using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using System.Collections;

public class NPCHealthDisplay : MonoBehaviour
{
    [Header("Настройки здоровья")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] public float currentHealth = 100f;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0, 2f, 0);

    [Header("Обратная связь при уроне")]
    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private GameObject damageTextPrefab2;
    [SerializeField] private GameObject boneParticleEffect;
    [SerializeField] private Color damageFlashColor = Color.red;
    [SerializeField] private Color damageFlashColor2 = Color.green;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Награды")]
    [SerializeField] private int expReward = 10;

    [Header("Визуальные элементы")]
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private bool IsBoss = false;
    [SerializeField] private GameObject Ob1;
    [SerializeField] private GameObject Ob2;
    [SerializeField] private GameObject Ob3;

    [Header("Действия при смерти")]
    [SerializeField] private GameObject objectToActivateOnDeath;
    [SerializeField] private GameObject objectToActivateOnDeath2;
    [SerializeField] private GameObject objectToDeactivateOnDeath;
    [SerializeField] private Animator animatorToTriggerOnDeath;
    [SerializeField] private string animationTriggerName = "Death";
    [SerializeField] private MonoBehaviour scriptToEnableOnDeath;
    [SerializeField] private MonoBehaviour scriptToDisableOnDeath;
    [SerializeField] private UnityEvent onDeathEvent;

    [Header("Эффект распада при смерти")]
    [SerializeField] private bool disintegrateOnDeath = false;
    [SerializeField] private float disintegrationDuration = 0.8f;

    [Header("Эффект смерти босса")]
    [SerializeField] private float bossDeathDuration = 2f;
    [SerializeField] private float bossDeathShakeAmount = 0.15f;
    [SerializeField] private ParticleSystem bossDeathParticleSystemPrefab;

    // Новое поле для текста парирования
    [Header("Обратная связь при парировании")]
    [SerializeField] private GameObject parryTextPrefab;

    private GameObject healthBarInstance;
    private Text healthText;
    private Slider healthSlider;
    private Image healthFillImage;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isFlashing = false;

    public float GetCurrentHealth() => currentHealth;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        // Ищем HealthBarTag в дочерних объектах
        healthBarInstance = GetComponentInChildren<HealthBarTag>()?.gameObject;

        if (healthBarInstance == null && healthBarPrefab != null)
        {
            healthBarInstance = Instantiate(healthBarPrefab, transform.position + healthBarOffset, Quaternion.identity);
            healthBarInstance.transform.SetParent(transform);
            healthText = healthBarInstance.GetComponentInChildren<Text>();
            healthSlider = healthBarInstance.GetComponentInChildren<Slider>();
            UpdateHealthDisplay();
        }
        else if (healthBarInstance != null)
        {
            healthText = healthBarInstance.GetComponentInChildren<Text>();
            healthSlider = healthBarInstance.GetComponentInChildren<Slider>();
            UpdateHealthDisplay();
        }

        if (healthSlider != null)
        {
            healthFillImage = healthSlider.fillRect?.GetComponent<Image>();
        }
    }

    private void Update()
    {
        if (healthBarInstance != null)
        {
            healthBarInstance.transform.position = transform.position + healthBarOffset;
            healthBarInstance.transform.rotation = Camera.main.transform.rotation;
        }

        if (!isFlashing && spriteRenderer != null && spriteRenderer.color != originalColor)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthDisplay();

        if (damage > 0 && currentHealth < maxHealth)
            ShowDamageEffects(damage);
        if (damage < 0)
            ShowHealthEffects(damage);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void ShowDamageEffects(float damage)
    {
        StartCoroutine(FlashRed());
        ShowDamageText(damage);
        SpawnBoneEffect();
    }

    private void ShowHealthEffects(float damage)
    {
        StartCoroutine(FlashGreen());
        ShowDamageText2(-damage);
    }

    private IEnumerator FlashRed()
    {
        if (spriteRenderer != null)
        {
            isFlashing = true;
            spriteRenderer.color = damageFlashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            isFlashing = false;
        }
    }

    private IEnumerator FlashGreen()
    {
        if (spriteRenderer != null)
        {
            isFlashing = true;
            spriteRenderer.color = damageFlashColor2;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            isFlashing = false;
        }
    }

    private void ShowDamageText(float damage)
    {
        if (damageTextPrefab != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 1.5f;
            GameObject damageText = Instantiate(damageTextPrefab, spawnPosition, Quaternion.identity);

            DamageText damageTextScript = damageText.GetComponent<DamageText>();
            if (damageTextScript != null)
            {
                damageTextScript.SetDamage(damage);
            }
        }
    }

    private void ShowDamageText2(float damage)
    {
        if (damageTextPrefab2 != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 1.5f;
            GameObject damageText = Instantiate(damageTextPrefab2, spawnPosition, Quaternion.identity);

            DamageText damageTextScript = damageText.GetComponent<DamageText>();
            if (damageTextScript != null)
            {
                damageTextScript.SetDamage(damage);
            }
        }
    }

    private void SpawnBoneEffect()
    {
        if (boneParticleEffect != null)
        {
            Instantiate(boneParticleEffect, transform.position, Quaternion.identity);
        }
    }

    private void Die()
    {
        if (IsBoss)
        {
            StartCoroutine(BossDeathEffect());
        }
        else if (disintegrateOnDeath)
        {
            StartCoroutine(DisintegrateCoroutine());
        }
        else
        {
            GiveExpToPlayer();

            if (IsBoss)
            {
                if (Ob1 != null) Destroy(Ob1);
                if (Ob2 != null) Destroy(Ob2);
                if (Ob3 != null) Destroy(Ob3);
            }

            PerformDeathActions();

            // СНАЧАЛА удаляем health bar, ПОТОМ объект
            if (healthBarInstance != null)
                Destroy(healthBarInstance);
                
            Destroy(gameObject);
        }
    }

    private IEnumerator DisintegrateCoroutine()
    {
        // Отключаем коллайдер, чтобы избежать повторного взаимодействия
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Отключаем все скрипты атак, чтобы они не мешали
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script != this && script.enabled)
            {
                script.enabled = false;
            }
        }

        GiveExpToPlayer();

        if (IsBoss)
        {
            if (Ob1 != null) Destroy(Ob1);
            if (Ob2 != null) Destroy(Ob2);
            if (Ob3 != null) Destroy(Ob3);
        }

        PerformDeathActions();

        float elapsed = 0f;
        Vector3 initialScale = transform.localScale;
        Color startColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        float startAlpha = startColor.a;

        while (elapsed < disintegrationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / disintegrationDuration;

            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = Mathf.Lerp(startAlpha, 0f, t);
                spriteRenderer.color = c;
            }

            yield return null;
        }

        if (healthBarInstance != null) Destroy(healthBarInstance);
        Destroy(gameObject);
    }

    private IEnumerator BossDeathEffect()
    {
        // Отключаем коллайдер и лишние скрипты
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script != this && script.enabled)
                script.enabled = false;
        }

        GiveExpToPlayer();

        // Уничтожаем объекты, привязанные к боссу
        if (Ob1 != null) Destroy(Ob1);
        if (Ob2 != null) Destroy(Ob2);
        if (Ob3 != null) Destroy(Ob3);

        PerformDeathActions();

        // Запускаем систему частиц (текстура настраивается в префабе)
        ParticleSystem psInstance = null;
        if (bossDeathParticleSystemPrefab != null)
        {
            psInstance = Instantiate(bossDeathParticleSystemPrefab, transform.position, Quaternion.identity);
            psInstance.Play();
        }

        Vector3 originalLocalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < bossDeathDuration)
        {
            elapsed += Time.deltaTime;

            // Тряска
            Vector2 shakeOffset = Random.insideUnitCircle * bossDeathShakeAmount;
            transform.localPosition = originalLocalPos + (Vector3)shakeOffset;

            yield return null;
        }

        // Возвращаем позицию
        transform.localPosition = originalLocalPos;

        // Останавливаем частицы с небольшой задержкой, чтобы эффект завершился
        if (psInstance != null)
        {
            psInstance.Stop();
            Destroy(psInstance.gameObject, 1f);
        }

        if (healthBarInstance != null)
            Destroy(healthBarInstance);
        Destroy(gameObject);
    }

    private void PerformDeathActions()
    {
        if (objectToActivateOnDeath != null)
            objectToActivateOnDeath.SetActive(true);
        if (objectToActivateOnDeath2 != null)
            objectToActivateOnDeath2.SetActive(true);

        if (objectToDeactivateOnDeath != null)
            objectToDeactivateOnDeath.SetActive(false);

        if (animatorToTriggerOnDeath != null && !string.IsNullOrEmpty(animationTriggerName))
            animatorToTriggerOnDeath.SetTrigger(animationTriggerName);

        if (scriptToEnableOnDeath != null)
            scriptToEnableOnDeath.enabled = true;

        if (scriptToDisableOnDeath != null)
            scriptToDisableOnDeath.enabled = false;

        onDeathEvent.Invoke();
    }

    private void GiveExpToPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerExperience playerExp = player.GetComponent<PlayerExperience>();
            if (playerExp != null)
            {
                playerExp.AddExperience(expReward);
            }
        }
    }

    private void UpdateHealthDisplay()
    {
        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
            healthText.color = new Color32(255, 128, 0, 255);

            if (currentHealth <= maxHealth * 0.25f)
                healthText.color = Color.red;
            else if (currentHealth <= maxHealth * 0.5f)
                healthText.color = new Color32(255, 128, 0, 255);
            else
                healthText.color = Color.green;
        }

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth / maxHealth;

            if (healthFillImage != null)
            {
                if (currentHealth <= maxHealth * 0.25f)
                    healthFillImage.color = Color.white;
                else if (currentHealth <= maxHealth * 0.5f)
                    healthFillImage.color = new Color32(255, 255, 255, 255);
                else
                    healthFillImage.color = Color.white;
            }
        }
    }

    // Исправленный метод для отображения текста "Парирован" + эффекты камеры
    public void ShowParryText(Vector3 worldPosition)
    {
        GameObject prefabToUse = parryTextPrefab != null ? parryTextPrefab : damageTextPrefab;
        if (prefabToUse == null) return;

        GameObject parryText = Instantiate(prefabToUse, worldPosition, Quaternion.identity);
        DamageText damageTextScript = parryText.GetComponent<DamageText>();
        
        if (damageTextScript != null)
        {
            damageTextScript.SetDamage(0);
        }
        
        // Ищем компонент Text только если это parryTextPrefab
        if (parryTextPrefab != null)
        {
            Text tmpText = parryText.GetComponentInChildren<Text>();
            if (tmpText != null)
            {
                tmpText.text = "Parried!";
                tmpText.color = Color.cyan; // Изменил на голубой для лучшей видимости
            }
        }

        // --- ЭФФЕКТЫ ПАРИРОВАНИЯ (ТРЯСКА + ЗАМЕДЛЕНИЕ) ---
        CameraEffects cameraFx = FindObjectOfType<CameraEffects>();
        if (cameraFx != null)
        {
            cameraFx.PlayParryEffects(); // вызывает тряску и слоу-мо
        }
    }
}