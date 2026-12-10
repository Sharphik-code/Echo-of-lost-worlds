using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Watch_play_1 : MonoBehaviour
{
    [SerializeField] public Transform player;
    [SerializeField] private float speed;
    [SerializeField] private float shakeDuration = 0f;
    [SerializeField] private float shakeAmount = 0.1f;
    [SerializeField] private float decreaseFactor = 1.0f;

    private Vector3 originalPos;
    private Vector3 targetPos;
    private bool isShaking = false;
    public bool ShakeStart = false;
    public float BlockSt = 0;

    public bool NBlok = false;

    private void Start()
    {
        // ���������� ��������� ��� �������
        Time.timeScale = 1f;
        ResetShake();
        if (ShakeStart)
            ShakeCamera(1f, 0.2f);
    }
    

    private void ResetShake()
    {
        shakeDuration = 0f;
        isShaking = false;
    }

    private void OnEnable()
    {
        // ���������� ��� ��������� ��������� �������
        ResetShake();
    }

    private void Update()
    {
        // �������� ������� ������
        targetPos = player.position;
        targetPos.z = -10f;

        // ������� ����������� � ������� ������
        transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);

        // ����������� �� x � y
        if (transform.position.x < BlockSt)
            transform.position = new Vector3(BlockSt, transform.position.y, targetPos.z);
        if (transform.position.y < 0f)
            transform.position = new Vector3(transform.position.x, 0f, targetPos.z);
        if (transform.position.y > 0.345f && NBlok)
            transform.position = new Vector3(transform.position.x, 0.344f, targetPos.z);

        // ������ ������
        if (shakeDuration > 0)
        {
            if (!isShaking)
            {
                originalPos = transform.position;
                isShaking = true;
            }

            transform.position = originalPos + Random.insideUnitSphere * shakeAmount;

            shakeDuration -= Time.deltaTime * decreaseFactor;
        }
        else if (isShaking)
        {
            ResetShake();
            // ������������ � �������� ��������
            transform.position = originalPos;
        }
    }

    public void ShakeCamera(float duration, float amount)
    {
        shakeDuration = duration;
        shakeAmount = amount;
    }
}

