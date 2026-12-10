using UnityEngine;

public class TeleportFun : MonoBehaviour
{
    [Header("��������� ���������")]
    public Transform teleportDestination; // ������� ����� ���������
    public float teleportDelay = 0f; // �������� ����� ����������
    public bool resetVelocity = true; // ���������� �� �������� �������

    [Header("�������")]
    public ParticleSystem teleportEffect; // ������ ��������� (�����������)
    public AudioClip teleportSound; // ���� ��������� (�����������)
    public Animator an;

    public GameObject Player;

    public void TP()
    {
        StartCoroutine(TeleportObject(Player.gameObject));
        if (an != null)
             an.SetTrigger("Tem");

    }

    private System.Collections.IEnumerator TeleportObject(GameObject objectToTeleport)
    {
        // ������������� ������ ����� ����������
        if (teleportEffect != null)
            Instantiate(teleportEffect, objectToTeleport.transform.position, Quaternion.identity);

        if (teleportSound != null)
            AudioSource.PlayClipAtPoint(teleportSound, transform.position);

        // ���� ��������� ��������
        if (teleportDelay > 0)
            yield return new WaitForSeconds(teleportDelay);

        // ������������� ������
        Teleport(objectToTeleport);
    }

    private void Teleport(GameObject objectToTeleport)
    {
        if (teleportDestination == null)
        {
            Debug.LogWarning("�� ��������� ����� ���������!");
            return;
        }


        // �������� Rigidbody2D ��� ������ ��������
        Rigidbody2D rb = objectToTeleport.GetComponent<Rigidbody2D>();

        // ��������� �������� (���� ����)
        Transform originalParent = objectToTeleport.transform.parent;

        // �������������
        objectToTeleport.transform.position = teleportDestination.position;

        // ��������������� ��������
        objectToTeleport.transform.parent = originalParent;

        // ���������� �������� ���� �����
        if (resetVelocity && rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // ������ ����� ���������
        if (teleportEffect != null)
            Instantiate(teleportEffect, teleportDestination.position, Quaternion.identity);
    }
}