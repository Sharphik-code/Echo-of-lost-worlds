using UnityEngine;

public class DustParticleLightReaction : MonoBehaviour
{
    public Light[] sceneLights;
    public Color darkColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);
    public Color lightColor = new Color(1f, 1f, 1f, 0.5f);
    public float lightIntensityThreshold = 0.1f;
    
    private ParticleSystem particleSystem;
    private ParticleSystem.Particle[] particles;

    void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
        
        // Автоматически находим все 3D источники света
        if (sceneLights == null || sceneLights.Length == 0)
            sceneLights = FindObjectsOfType<Light>();
    }

    void LateUpdate()
    {
        if (particleSystem == null || sceneLights == null) return;

        int numParticles = particleSystem.GetParticles(particles);
        
        for (int i = 0; i < numParticles; i++)
        {
            Vector3 particlePos = particles[i].position;
            Color finalColor = darkColor;
            float maxLightEffect = 0f;

            // Проверяем все 3D источники света
            foreach (Light light in sceneLights)
            {
                if (light == null || !light.isActiveAndEnabled || !light.enabled) continue;
                if (light.type != LightType.Point) continue;
                
                float distance = Vector3.Distance(particlePos, light.transform.position);
                float lightRadius = light.range;
                float lightEffect = Mathf.Clamp01(1 - distance / lightRadius) * light.intensity;

                if (lightEffect > maxLightEffect)
                    maxLightEffect = lightEffect;
            }

            // Применяем эффект света
            if (maxLightEffect > lightIntensityThreshold)
            {
                float t = Mathf.Clamp01(maxLightEffect);
                finalColor = Color.Lerp(darkColor, lightColor, t);
            }

            particles[i].startColor = finalColor;
        }

        particleSystem.SetParticles(particles, numParticles);
    }
}