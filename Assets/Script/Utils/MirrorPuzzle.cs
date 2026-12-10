using UnityEngine;
using UnityEngine.UI;

public class MirrorPuzzle : MonoBehaviour
{
    [Header("References")]
    public GameObject puzzlePanel;
    public LineRenderer lightBeam;
    public Mirror[] mirrors;
    public Transform lightSource;
    public Transform targetLock;
    public Image lockImage;
    public Image mapReward;
    public float beamMaxDistance = 100f;
    public LayerMask mirrorLayer;

    private bool isActive = false;
    private bool isSolved = false;

    private void Start()
    {
        puzzlePanel.SetActive(false);
        mapReward.gameObject.SetActive(false);
        lightBeam.gameObject.SetActive(false);
    }

    public void ActivatePuzzle()
    {
        isActive = true;
        puzzlePanel.SetActive(true);
        lightBeam.gameObject.SetActive(true);
        UpdateLightBeam();
    }

    public void DeactivatePuzzle()
    {
        isActive = false;
        puzzlePanel.SetActive(false);
        lightBeam.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!isActive || isSolved) return;

        // Проверяем вращение зеркал
        bool mirrorsRotated = false;
        foreach (var mirror in mirrors)
        {
            if (mirror.CheckRotation())
            {
                mirrorsRotated = true;
            }
        }

        if (mirrorsRotated)
        {
            UpdateLightBeam();
            CheckPuzzleSolution();
        }
    }

    private void UpdateLightBeam()
    {
        Vector2 currentPosition = lightSource.position;
        Vector2 currentDirection = lightSource.right;

        lightBeam.positionCount = 1;
        lightBeam.SetPosition(0, currentPosition);

        bool beamActive = true;
        int maxBounces = 10;
        int bounceCount = 0;

        while (beamActive && bounceCount < maxBounces)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPosition, currentDirection, beamMaxDistance, mirrorLayer);

            if (hit.collider != null)
            {
                Mirror mirror = hit.collider.GetComponent<Mirror>();
                if (mirror != null)
                {
                    lightBeam.positionCount++;
                    lightBeam.SetPosition(lightBeam.positionCount - 1, hit.point);

                    currentDirection = Vector2.Reflect(currentDirection, mirror.GetNormal());
                    currentPosition = hit.point;
                    bounceCount++;
                }
                else
                {
                    beamActive = false;
                }
            }
            else
            {
                beamActive = false;
            }
        }

        // Добавляем конечную точку луча
        Vector2 endPoint = currentPosition + currentDirection * beamMaxDistance;
        lightBeam.positionCount++;
        lightBeam.SetPosition(lightBeam.positionCount - 1, endPoint);
    }

    private void CheckPuzzleSolution()
    {
        // Проверяем, достиг ли луч замка
        Vector2 lastBeamPoint = lightBeam.GetPosition(lightBeam.positionCount - 1);
        if (Vector2.Distance(lastBeamPoint, targetLock.position) < 1f)
        {
            PuzzleSolved();
        }
    }

    private void PuzzleSolved()
    {
        isSolved = true;
        lockImage.color = Color.yellow; // Подсвечиваем замок
        mapReward.gameObject.SetActive(true);
        Debug.Log("Puzzle Solved! Map revealed.");

        // Здесь можно добавить дополнительные эффекты или логику
    }
}

[System.Serializable]
public class Mirror
{
    public Transform mirrorTransform;
    public float rotationSpeed = 30f;
    public KeyCode rotateClockwiseKey = KeyCode.RightArrow;
    public KeyCode rotateCounterClockwiseKey = KeyCode.LeftArrow;

    private float currentRotation = 0f;

    public bool CheckRotation()
    {
        bool wasRotated = false;

        if (Input.GetKey(rotateClockwiseKey))
        {
            currentRotation += rotationSpeed * Time.deltaTime;
            wasRotated = true;
        }
        else if (Input.GetKey(rotateCounterClockwiseKey))
        {
            currentRotation -= rotationSpeed * Time.deltaTime;
            wasRotated = true;
        }

        if (wasRotated)
        {
            mirrorTransform.localRotation = Quaternion.Euler(0, 0, currentRotation);
        }

        return wasRotated;
    }

    public Vector2 GetNormal()
    {
        // Возвращаем нормаль к поверхности зеркала
        return mirrorTransform.up;
    }
}