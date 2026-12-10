using System.Collections;
using UnityEngine;

/// <summary>
/// Компонент облачка. Управляет появлением, движением к игроку и исчезновением.
/// </место>
public class Cloud : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _distanceThreshold = 0.5f;

    [Header("Настройки прозрачности")]
    [SerializeField] private float _fadeInTime = 1f;
    [SerializeField] private float _fadeOutTime = 0.8f;
    [SerializeField] private float _maxAlpha = 0.9f;

    private Transform _target;
    private SpriteRenderer _spriteRenderer;
    private Color _startColor;
    private State _currentState;

    private enum State { Appearing, Moving, Dissolving }

    /// <summary>
    /// Инициализирует облачко: цель, спрайт (из фабрики), случайный масштаб и поворот.
    /// </summary>
    public void Initialize(Transform target)
    {
        _target = target;
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // Устанавливаем общий спрайт, созданный фабрикой
        _spriteRenderer.sprite = CloudFactory.GetCloudSprite();

        // Случайный размер (облачка пушистые)
        float scale = Random.Range(0.7f, 1.3f);
        transform.localScale = Vector3.one * scale;

        // Случайный поворот для разнообразия
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360f));

        _startColor = _spriteRenderer.color;
        _startColor.a = 0f;
        _spriteRenderer.color = _startColor;

        _currentState = State.Appearing;
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < _fadeInTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, _maxAlpha, elapsed / _fadeInTime);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(_maxAlpha);
        _currentState = State.Moving;
    }

    private void Update()
    {
        if (_currentState == State.Moving && _target != null)
        {
            // Двигаемся к текущей позиции игрока
            Vector3 direction = (_target.position - transform.position).normalized;
            transform.position += direction * _speed * Time.deltaTime;

            // Проверка достижения цели
            float distance = Vector3.Distance(transform.position, _target.position);
            if (distance <= _distanceThreshold)
            {
                _currentState = State.Dissolving;
                StartCoroutine(FadeOutAndDestroy());
            }
        }
    }

    private IEnumerator FadeOutAndDestroy()
    {
        float elapsed = 0f;
        float startAlpha = _spriteRenderer.color.a;

        while (elapsed < _fadeOutTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, 0f, elapsed / _fadeOutTime);
            SetAlpha(alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void SetAlpha(float alpha)
    {
        Color c = _spriteRenderer.color;
        c.a = alpha;
        _spriteRenderer.color = c;
    }
}

/// <summary>
/// Фабрика, создающая и кэширующая процедурный спрайт облачка (белый круг с плавным краем).
/// </summary>
public static class CloudFactory
{
    private static Sprite _cloudSprite;

    public static Sprite GetCloudSprite()
    {
        if (_cloudSprite == null)
        {
            _cloudSprite = CreateCloudSprite();
        }
        return _cloudSprite;
    }

    private static Sprite CreateCloudSprite()
    {
        int size = 64; // разрешение текстуры
        float radius = size * 0.4f; // радиус круга
        Color color = Color.white;

        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        Vector2 center = new Vector2(size / 2f, size / 2f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float alpha = 0f;

                if (distance <= radius)
                {
                    // Плавное убывание прозрачности от центра к краям
                    float t = distance / radius; // 0 в центре, 1 на краю
                    alpha = Mathf.Lerp(1f, 0f, t * t); // квадратичное затухание для мягкости
                }

                // Добавляем небольшую шероховатость с помощью шума (опционально)
                // alpha += Random.Range(-0.1f, 0.1f);

                Color pixelColor = color;
                pixelColor.a = Mathf.Clamp01(alpha);
                pixels[y * size + x] = pixelColor;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        // Создаём спрайт с pivot в центре
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}

/// <summary>
/// Менеджер эффекта. Вызывает появление облачков по команде.
/// Прикрепите к пустому объекту на сцене и укажите игрока.
/// </summary>
public class CloudEffectSpawner : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Transform _player;       // цель облачков
    [SerializeField] private GameObject _cloudPrefab; // префаб с компонентом Cloud

    [Header("Параметры появления")]
    [SerializeField] private int _cloudCount = 15;
    [SerializeField] private float _spawnRadius = 5f; // облачка появляются в радиусе вокруг игрока
    [SerializeField] private float _minSpawnDistance = 3f; // минимальное расстояние от игрока (чтобы не сразу в нём)

    private void Start()
    {
        if (_cloudPrefab == null)
        {
            Debug.LogError("Cloud prefab not assigned!");
            return;
        }

        // Убедимся, что на префабе есть компонент Cloud и SpriteRenderer
        if (!_cloudPrefab.GetComponent<Cloud>() || !_cloudPrefab.GetComponent<SpriteRenderer>())
        {
            Debug.LogError("Cloud prefab must have Cloud script and SpriteRenderer!");
        }
    }

    /// <summary>
    /// Запускает эффект. Можно вызвать из другого скрипта или привязать к событию.
    /// </summary>
    public void PlayEffect()
    {
        if (_player == null)
        {
            Debug.LogWarning("Player target is not set. Effect won't play.");
            return;
        }

        for (int i = 0; i < _cloudCount; i++)
        {
            // Генерируем случайную позицию в пределах кольца вокруг игрока
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(_minSpawnDistance, _spawnRadius);
            Vector3 spawnPos = _player.position + new Vector3(randomCircle.x, randomCircle.y, 0);

            GameObject cloudObj = Instantiate(_cloudPrefab, spawnPos, Quaternion.identity);
            Cloud cloud = cloudObj.GetComponent<Cloud>();
            cloud.Initialize(_player);
        }
    }
}