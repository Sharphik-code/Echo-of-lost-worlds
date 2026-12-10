using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CitizenAI : MonoBehaviour
{
    public enum CitizenState { Idle, GoingToWork, Working, ReturningHome, WaitingForWork }

    [Header("��������� ��������")]
    public float moveSpeed = 8f;
    public float rotationSpeed = 5f;
    public float stopDistance = 2f;
    public float workDuration = 30f;

    [Header("������� ���������")]
    public CitizenState currentState = CitizenState.Idle;
    public HouseBehaviour home;
    public ZoneBehaviour workplace;

    [Header("����� ������")]
    public float findWorkInterval = 10f; // �������� ������ ������ � ��������

    private float workTimer = 0f;
    private bool isMoving = false;
    private List<Vector3> currentPath = new List<Vector3>();
    private int currentPathIndex = 0;
    private float findWorkTimer = 0f;
    private bool hasValidWorkplace = false;

    void Start()
    {
        // ���� ������ ��� ������
        FindWorkplace();

        // ���� ����� ������ - ��������� ��������� ����
        if (workplace != null)
        {
            hasValidWorkplace = true;
            StartCoroutine(LifeCycle());
        }
        else
        {
            // ���� ������ ��� - ��������� � ����� ��������
            currentState = CitizenState.WaitingForWork;
            findWorkTimer = findWorkInterval;
            Debug.Log("������ �������, �� ������ ���. ��������...");
        }
    }

    void Update()
    {
        // ���� ��� ������, ������������ ����
        if (!hasValidWorkplace)
        {
            findWorkTimer -= Time.deltaTime;
            if (findWorkTimer <= 0)
            {
                FindWorkplace();
                if (workplace != null)
                {
                    hasValidWorkplace = true;
                    StartCoroutine(LifeCycle());
                }
                else
                {
                    findWorkTimer = findWorkInterval;
                    Debug.Log("������ �� �������, ���������� �����...");
                }
            }
        }

        if (isMoving && currentPath.Count > 0 && currentPathIndex < currentPath.Count)
        {
            MoveAlongPath();
        }
    }

    IEnumerator LifeCycle()
    {
        Debug.Log("������ ���������� ����� ������");

        while (true)
        {
            // ���������, ��� ������� ����� ��� ��� ����������
            if (workplace == null)
            {
                Debug.Log("������� ����� ����������. ����������� �����.");
                currentState = CitizenState.ReturningHome;
                FindPathTo(home.transform.position);
                isMoving = true;

                // ���� ���� �������� �����
                yield return StartCoroutine(WaitForDestination(home.transform.position));

                // �������� ����� ����� ������
                currentState = CitizenState.WaitingForWork;
                hasValidWorkplace = false;
                findWorkTimer = findWorkInterval;
                yield break; // ��������� ������� ����
            }

            // 1. ���� �� ������
            currentState = CitizenState.GoingToWork;
            yield return StartCoroutine(GoToWork());

            // 2. ��������
            currentState = CitizenState.Working;
            yield return StartCoroutine(Work());

            // 3. ������������ �����
            currentState = CitizenState.ReturningHome;
            yield return StartCoroutine(ReturnHome());

            // 4. �������� ����
            currentState = CitizenState.Idle;
            yield return new WaitForSeconds(Random.Range(10f, 20f));
        }
    }

    IEnumerator GoToWork()
    {
        if (workplace == null) yield break;

        Vector3 targetPos;
        try { targetPos = workplace.transform.position; }
        catch { yield break; }

        FindPathTo(targetPos);
        isMoving = true;

        yield return StartCoroutine(WaitForDestination(targetPos));
        isMoving = false;
    }

    IEnumerator Work()
    {
        workTimer = workDuration;

        while (workTimer > 0)
        {
            // ���������, ��� ������� ����� ��� ��� ����������
            if (workplace == null)
            {
                Debug.Log("������� ����� ���������� �� ����� ������.");
                yield break;
            }

            workTimer -= Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator ReturnHome()
    {
        if (home == null) yield break;

        FindPathTo(home.transform.position);
        isMoving = true;

        yield return StartCoroutine(WaitForDestination(home.transform.position));
        isMoving = false;
    }

    IEnumerator WaitForDestination(Vector3 destination)
    {
        float timeout = 120f; // ������������ ����� ���� (2 ������)
        float timer = 0f;

        while (currentPathIndex < currentPath.Count && timer < timeout && Vector3.Distance(transform.position, destination) > stopDistance)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (timer >= timeout)
        {
            Debug.LogWarning("������ �� ����� �� ���� �� ���������� �����!");
        }
    }

    void FindPathTo(Vector3 destination)
    {
        currentPath.Clear();
        currentPathIndex = 0;

        if (RoadPathManager.Instance != null)
        {
            currentPath = RoadPathManager.Instance.FindPath(transform.position, destination);
        }
        else
        {
            currentPath.Add(transform.position);
            currentPath.Add(destination);
        }
    }

    void MoveAlongPath()
    {
        Vector3 targetPoint = currentPath[currentPathIndex];
        Vector3 direction = targetPoint - transform.position;
        direction.y = 0;

        if (direction.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint) < stopDistance)
        {
            currentPathIndex++;

            if (currentPathIndex >= currentPath.Count)
            {
                isMoving = false;
            }
        }
    }

    void FindWorkplace()
    {
        ZoneBehaviour[] allZones = FindObjectsOfType<ZoneBehaviour>();
        List<ZoneBehaviour> workZones = new List<ZoneBehaviour>();

        foreach (ZoneBehaviour zone in allZones)
        {
            if (zone.zoneType == ZoneBehaviour.BuildingType.Industrial ||
                zone.zoneType == ZoneBehaviour.BuildingType.Commercial)
            {
                // ���������, ��� ������ �������
                if (zone.gameObject.activeInHierarchy)
                {
                    workZones.Add(zone);
                }
            }
        }

        if (workZones.Count > 0)
        {
            workplace = workZones[Random.Range(0, workZones.Count)];
            Debug.Log($"������� ������: {workplace.zoneType} � ������� {workplace.transform.position}");
        }
        else
        {
            workplace = null;
            Debug.Log("������� ���� �� �������");
        }
    }

    // �������� ����� SetHome ����� ������ �� ������ ������ ��������������:
    public void SetHome(HouseBehaviour homeBehaviour)
    {
        home = homeBehaviour;
        hasValidWorkplace = false;
        currentState = CitizenState.WaitingForWork;
        findWorkTimer = findWorkInterval;
    }

    void OnDestroy()
    {
        // ������������� ��� �������� ��� �����������
        StopAllCoroutines();
    }

    void OnDrawGizmos()
    {
        if (currentPath != null && currentPath.Count > 0)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < currentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
                Gizmos.DrawSphere(currentPath[i], 0.3f);
            }

            if (currentPathIndex < currentPath.Count)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, currentPath[currentPathIndex]);
                Gizmos.DrawSphere(currentPath[currentPathIndex], 0.5f);
            }
        }

        Color stateColor = Color.white;
        switch (currentState)
        {
            case CitizenState.Idle: stateColor = Color.gray; break;
            case CitizenState.GoingToWork: stateColor = Color.blue; break;
            case CitizenState.Working: stateColor = Color.yellow; break;
            case CitizenState.ReturningHome: stateColor = Color.green; break;
            case CitizenState.WaitingForWork: stateColor = Color.magenta; break;
        }

        Gizmos.color = stateColor;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
    }

    public void StartWorkCycle()
    {
        if (workplace == null) return;

        StopAllCoroutines();
        hasValidWorkplace = true;
        StartCoroutine(LifeCycle());
    }

    public bool IsWorking()
    {
        return currentState == CitizenState.Working;
    }

    public bool IsGoingToWork()
    {
        return currentState == CitizenState.GoingToWork;
    }


}