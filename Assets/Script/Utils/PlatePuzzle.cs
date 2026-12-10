using UnityEngine;

public class PlatePuzzle : MonoBehaviour
{
    [SerializeField] private GameObject[] plates; // Массив плит (должно быть 4)
    [SerializeField] private GameObject[] requiredObjects; // Массив требуемых объектов (должно быть 4)
    [SerializeField] private GameObject passage;
    [SerializeField] private GameObject passageUP;// Объект прохода (дверь, мост и т.д.)

    private void Update()
    {
        CheckPlates();
    }

    private void CheckPlates()
    {
        bool allCorrect = true;

        // Проверяем каждую плиту
        for (int i = 0; i < 4; i++)
        {
            Plate plateScript = plates[i].GetComponent<Plate>();

            if (plateScript == null || plateScript.currentObject == null ||
                plateScript.currentObject != requiredObjects[i])
            {
                allCorrect = false;
                break;
            }
        }

        // Если все плиты имеют правильные объекты, открываем проход
        if (allCorrect)
        {
            OpenPassage();
        }
        else
        {
            ClosePassage();
        }
    }

    private void OpenPassage()
    {
        if (passage != null)
        {
            passage.SetActive(false); // Или другие действия для "открытия"
            passageUP.SetActive(true);
        }
    }

    private void ClosePassage()
    {
        if (passage != null)
        {
            passage.SetActive(true); // Или другие действия для "закрытия"
            passageUP.SetActive(false);
        }
    }
}