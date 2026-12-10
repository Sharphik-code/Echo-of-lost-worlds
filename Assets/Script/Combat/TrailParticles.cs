using UnityEngine;

public class TrailParticles : MonoBehaviour
{
    public ParticleSystem trailParticles;
    public float emissionRate = 10f; // Количество частиц в секунду
    private float emissionInterval;
    private float timeSinceLastEmission;

    private void Start()
    {
        if (trailParticles == null)
            trailParticles = GetComponentInChildren<ParticleSystem>();

        emissionInterval = 1f / emissionRate;
    }

    private void Update()
    {
        // Если объект движется (можно заменить на проверку velocity)
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            timeSinceLastEmission += Time.deltaTime;

            if (timeSinceLastEmission >= emissionInterval)
            {
                trailParticles.Emit(1); // Создаём 1 частицу
                timeSinceLastEmission = 0f;
            }
        }
    }
}