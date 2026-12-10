using UnityEngine;
using System.Collections.Generic;

public class DialogueTrigger : MonoBehaviour
{
    public List<DialogueLine> dialogueLines;
    public DialogueSystem dialogueSystem;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueSystem.StartDialogue(dialogueLines);
            GetComponent<Collider2D>().enabled = false;
        }
    }
}