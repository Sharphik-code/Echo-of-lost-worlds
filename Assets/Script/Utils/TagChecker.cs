using UnityEngine;

public class TagChecker : MonoBehaviour
{
    [SerializeField] private int requiredCount = 3; // ����������� ���������� ��������
    [SerializeField] private GameObject objectToActivate; // ������ ��� ���������
    [SerializeField] private GameObject objectToDeactivate; // ������ ��� �����������
    public GameObject Dial;

    void Update()
    {
        // ������� ��� ������� � ����� "HI"
        GameObject[] hiObjects = GameObject.FindGameObjectsWithTag("HI");
        //print(hiObjects.Length);
        // ��������� ����������
        if (hiObjects.Length < requiredCount)
        {
            // ���� �������� ������ ������� ����������
            if (objectToActivate != null)
                objectToActivate.SetActive(true);

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(false);
                
            Dial.SetActive(false);
        }
        else
        {
            // ���� �������� ����������
            if (objectToActivate != null)
                objectToActivate.SetActive(false);

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(true);
        }
    }
}