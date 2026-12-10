using UnityEngine;

public class Teleporter2D : MonoBehaviour
{
    [Header("Настройки телепорта")]
    public Transform teleportDestination; // Целевая точка телепорта
    public float teleportDelay = 0f; // Задержка перед телепортом
    public bool resetVelocity = true; // Сбрасывать ли скорость объекта
    
    [Header("Эффекты")]
    public ParticleSystem teleportEffect; // Эффект телепорта (опционально)
    public AudioClip teleportSound; // Звук телепорта (опционально)
    public Animator an;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportObject(other.gameObject));
            if (an != null)
                an.SetTrigger("Tem");
        }
            
    }
    
    private System.Collections.IEnumerator TeleportObject(GameObject objectToTeleport)
    {
        // Воспроизводим эффект перед телепортом
        if (teleportEffect != null)
            Instantiate(teleportEffect, objectToTeleport.transform.position, Quaternion.identity);
        
        if (teleportSound != null)
            AudioSource.PlayClipAtPoint(teleportSound, transform.position);
        
        // Ждем указанную задержку
        if (teleportDelay > 0)
            yield return new WaitForSeconds(teleportDelay);
        
        // Телепортируем объект
        Teleport(objectToTeleport);
    }
    
    private void Teleport(GameObject objectToTeleport)
    {
        if (teleportDestination == null)
        {
            Debug.LogWarning("Не назначена точка телепорта!");
            return;
        }
        
        
        // Получаем Rigidbody2D для сброса скорости
        Rigidbody2D rb = objectToTeleport.GetComponent<Rigidbody2D>();
        
        // Сохраняем родителя (если есть)
        Transform originalParent = objectToTeleport.transform.parent;
        
        // Телепортируем
        objectToTeleport.transform.position = teleportDestination.position;
        
        // Восстанавливаем родителя
        objectToTeleport.transform.parent = originalParent;
        
        // Сбрасываем скорость если нужно
        if (resetVelocity && rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        
        // Эффект после телепорта
        if (teleportEffect != null)
            Instantiate(teleportEffect, teleportDestination.position, Quaternion.identity);
    }
}