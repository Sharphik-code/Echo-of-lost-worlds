using UnityEngine;
using System.Collections;

public class UltraSimpleTeleport : MonoBehaviour
{
    public Transform teleportPoint;
    public SpriteRenderer fadeSprite;

    private bool canTeleport = false;

    void Update()
    {
        if (canTeleport && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(DoTeleport());
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
            canTeleport = true;
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
            canTeleport = false;
    }

    IEnumerator DoTeleport()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || teleportPoint == null) yield break;

        // Затемнение
        if (fadeSprite != null)
        {
            float alpha = 0;
            while (alpha < 1)
            {
                alpha += Time.deltaTime * 5f;
                Color c = fadeSprite.color;
                c.a = alpha;
                fadeSprite.color = c;
                yield return null;
            }
        }

        // Телепорт
        player.transform.position = teleportPoint.position;

        yield return new WaitForSeconds(0.2f);

        // Осветление
        if (fadeSprite != null)
        {
            float alpha = 1;
            while (alpha > 0)
            {
                alpha -= Time.deltaTime * 3f;
                Color c = fadeSprite.color;
                c.a = alpha;
                fadeSprite.color = c;
                yield return null;
            }
        }
    }
}