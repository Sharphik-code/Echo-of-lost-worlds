using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaveTrail : MonoBehaviour
{
    public GameObject trailPrefab; // префаб следа
    private List<GameObject> trails = new List<GameObject>(); // список созданных следов

    private void Update()
    {
        // Сначала обрабатываем движение следов и удаление далеких
        for (int i = trails.Count - 1; i >= 0; i--)
        {
            GameObject trail = trails[i];
            
            if (trail == null)
            {
                trails.RemoveAt(i);
                continue;
            }
            
            // Двигаем след
            trail.transform.position -= Vector3.forward * Time.deltaTime;
            
            // Проверяем условия удаления
            float distance = Vector3.Distance(transform.position, trail.transform.position);
            if (trail.transform.position.z < -1f || distance > 0.1f)
            {
                Destroy(trail);
                trails.RemoveAt(i);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameObject trail = Instantiate(trailPrefab, transform.position, Quaternion.identity);
        trails.Add(trail);
    }
}