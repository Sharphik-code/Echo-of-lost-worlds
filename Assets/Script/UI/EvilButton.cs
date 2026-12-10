using UnityEngine;
using UnityEngine.UI;

public class EvilButton : MonoBehaviour {
    public Button button;
    public float runSpeed = 5f;
    
    void Start() {
        button.onClick.AddListener(RunAway);
    }

    void RunAway() {
        Vector2 randomPos = new Vector2(
            Random.Range(-Screen.width/2, Screen.width/2),
            Random.Range(-Screen.height/2, Screen.height/2)
        );
        button.transform.position = randomPos;
    }
}