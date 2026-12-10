using UnityEngine;
using UnityEngine.UI;

public class CameraEffects : MonoBehaviour
{
    [Header("Screen Flash Settings")]
    [SerializeField] private Image flashImage;
    [SerializeField] private Color flashColor = new Color(1f, 0f, 0f, 0.3f);
    [SerializeField] private float flashDuration = 0.2f;

    [Header("Camera Shake Settings")]
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.8f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip deathSound;

    private AudioSource audioSource;
    private Vector3 shakeOffset = Vector3.zero;
    private bool isShaking = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Настройка flash image
        if (flashImage != null)
        {
            flashImage.color = Color.clear;
            flashImage.raycastTarget = false;
        }
    }

    public void TriggerDamageEffects()
    {
        ScreenFlash();
        CameraShake();
        PlayDamageSound();
    }

    public void TriggerDeathEffects()
    {
        ScreenFlash();
        CameraShake(0.5f, 0.2f);
        PlayDeathSound();
    }

    public void ScreenFlash()
    {
        if (flashImage != null)
        {
            StartCoroutine(FlashRoutine());
        }
    }

    private System.Collections.IEnumerator FlashRoutine()
    {
        flashImage.color = flashColor;
        yield return new WaitForSeconds(flashDuration);

        float elapsed = 0f;
        Color startColor = flashColor;
        Color endColor = Color.clear;

        while (elapsed < flashDuration)
        {
            flashImage.color = Color.Lerp(startColor, endColor, elapsed / flashDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        flashImage.color = Color.clear;
    }

    public void CameraShake(float customDuration = 0f, float customMagnitude = 0f)
    {
        if (isShaking) return;

        float duration = customDuration > 0 ? customDuration : shakeDuration;
        float magnitude = customMagnitude > 0 ? customMagnitude : shakeMagnitude;

        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private System.Collections.IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        isShaking = true;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            shakeOffset = new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        isShaking = false;
    }

    // Public метод для получения текущего смещения от тряски
    public Vector3 GetShakeOffset()
    {
        return shakeOffset;
    }

    private void PlayDamageSound()
    {
        if (damageSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(damageSound);
        }
    }

    private void PlayDeathSound()
    {
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
    }

    public void PlayShayk()
    {
        CameraShake(0.3f, 0.8f);
    }

    // ---------- НОВЫЕ МЕТОДЫ ----------
    public void SlowMotion(float duration, float timeScale = 0.2f)
    {
        StartCoroutine(SlowMotionRoutine(duration, timeScale));
    }

    private System.Collections.IEnumerator SlowMotionRoutine(float duration, float timeScale)
    {
        float normalTime = 1f;
        float normalFixedDelta = Time.fixedDeltaTime;

        Time.timeScale = timeScale;
        Time.fixedDeltaTime = 0.02f * timeScale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = normalTime;
        Time.fixedDeltaTime = normalFixedDelta;
    }

    // Единый метод для парирования: тряска + замедление
    public void PlayParryEffects()
    {
        PlayShayk();
        SlowMotion(0.2f, 0.2f);
    }
}