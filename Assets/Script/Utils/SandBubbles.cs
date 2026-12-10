using UnityEngine;

public class SandBubbles : MonoBehaviour
{
    [Header("Основные настройки")]
    public Texture2D bubbleTexture;
    public Color bubbleColor = new Color(1, 0.8f, 0.6f, 0.7f);
    public float spawnRate = 20f;

    [Header("Поведение")]
    public float minSize = 0.1f;
    public float maxSize = 0.3f;
    public float minLifetime = 0.5f;
    public float maxLifetime = 1.5f;
    public float upwardSpeed = 0.5f;
    public float spread = 0.3f;

    private ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        ConfigureParticles();
    }

    void ConfigureParticles()
    {
        var main = ps.main;
        main.startSpeed = upwardSpeed;
        main.startLifetime = new ParticleSystem.MinMaxCurve(minLifetime, maxLifetime);
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startColor = bubbleColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = spawnRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spread;
        shape.randomDirectionAmount = 0.5f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.material.mainTexture = bubbleTexture;
    }
}