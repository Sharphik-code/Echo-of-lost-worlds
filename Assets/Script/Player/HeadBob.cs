using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Header("Head Bob Settings")]
    public float bobFrequency = 1.5f;
    public float bobHorizontalAmplitude = 0.1f;
    public float bobVerticalAmplitude = 0.05f;
    [Range(0, 1)] public float headBobSmoothing = 0.1f;

    [Header("Footstep Sounds")]
    public AudioClip[] footstepSounds;
    public AudioSource audioSource;
    
    private bool isGrounded = true;
    private float walkingTime;
    private Vector3 originalCameraPosition;
    private CharacterController characterController;
    private Camera playerCamera;

    void Start()
    {
        playerCamera = GetComponent<Camera>();
        characterController = GetComponentInParent<CharacterController>();
        originalCameraPosition = playerCamera.transform.localPosition;
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleHeadBob();
        CheckFootsteps();
    }

    void HandleHeadBob()
    {
        if (!isGrounded) return;

        Vector3 playerVelocity = characterController.velocity;
        float horizontalVelocity = new Vector3(playerVelocity.x, 0, playerVelocity.z).magnitude;

        if (Mathf.Abs(horizontalVelocity) > 0.1f)
        {
            walkingTime += Time.deltaTime * bobFrequency * Mathf.Clamp(horizontalVelocity, 0.5f, 2f);
            
            // Вычисляем покачивание камеры
            float horizontalOffset = Mathf.Sin(walkingTime) * bobHorizontalAmplitude;
            float verticalOffset = (Mathf.Sin(walkingTime * 2) * bobVerticalAmplitude) - bobVerticalAmplitude;
            
            Vector3 targetCameraPos = originalCameraPosition + new Vector3(horizontalOffset, verticalOffset, 0);
            
            // Плавное перемещение камеры
            playerCamera.transform.localPosition = Vector3.Lerp(
                playerCamera.transform.localPosition, 
                targetCameraPos, 
                headBobSmoothing
            );
        }
        else
        {
            // Плавное возвращение в исходное положение
            playerCamera.transform.localPosition = Vector3.Lerp(
                playerCamera.transform.localPosition, 
                originalCameraPosition, 
                headBobSmoothing
            );
            walkingTime = 0;
        }
    }

    void CheckFootsteps()
    {
        if (!isGrounded || footstepSounds.Length == 0) return;

        Vector3 playerVelocity = characterController.velocity;
        float horizontalVelocity = new Vector3(playerVelocity.x, 0, playerVelocity.z).magnitude;

        if (horizontalVelocity > 0.1f)
        {
            // Воспроизводим звук шага в такт покачиванию
            if (Mathf.Sin(walkingTime) > 0.95f && !audioSource.isPlaying)
            {
                PlayFootstepSound(horizontalVelocity);
            }
        }
    }

    void PlayFootstepSound(float speed)
    {
        if (footstepSounds.Length > 0)
        {
            // Выбираем случайный звук шага
            int randomIndex = Random.Range(0, footstepSounds.Length);
            audioSource.clip = footstepSounds[randomIndex];
            
            // Настраиваем громкость и pitch в зависимости от скорости
            audioSource.volume = Mathf.Clamp(speed / 2f, 0.3f, 1f);
            audioSource.pitch = Random.Range(0.8f, 1.2f) * Mathf.Clamp(speed / 1.5f, 0.8f, 1.2f);
            
            audioSource.Play();
        }
    }

    // Метод для внешнего контроля (например, из скрипта управления персонажем)
    public void SetGrounded(bool grounded)
    {
        isGrounded = grounded;
    }
}