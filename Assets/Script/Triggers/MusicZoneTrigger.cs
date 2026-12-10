using UnityEngine;

public class MusicZoneTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip newMusic; // Новая музыка для зоны
    [SerializeField] private float fadeDuration = 1f; // Плавность перехода

    public AudioSource _audioSource;
    private AudioClip _defaultMusic;
    private bool _isInZone;

    void Start()
    {
        // Находим AudioSource (должен быть на том же объекте или на отдельном "MusicManager")

        //_audioSource = GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>();
        _defaultMusic = _audioSource.clip; // Сохраняем дефолтную музыку
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !_isInZone)
        {
            _isInZone = true;
            StartCoroutine(FadeMusic(newMusic));
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && _isInZone)
        {
            _isInZone = false;
            StartCoroutine(FadeMusic(_defaultMusic));
        }
    }

    private System.Collections.IEnumerator FadeMusic(AudioClip targetClip)
    {
        float startVolume = _audioSource.volume;
        
        // Плавное уменьшение громкости
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            _audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        _audioSource.Stop();
        _audioSource.clip = targetClip;
        _audioSource.Play();

        // Плавное увеличение громкости
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            _audioSource.volume = Mathf.Lerp(0f, startVolume, t / fadeDuration);
            yield return null;
        }
    }
}