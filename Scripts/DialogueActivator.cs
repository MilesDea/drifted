using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueActivator : MonoBehaviour
{
    [SerializeField] private DialogueObject dialogueObject;
    [SerializeField] private DialogueDisplayer displayer; // drag in inspector
    [SerializeField] private TMP_Text interactionPrompt;   // assign your "Press F" text

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName; // leave empty = no scene change

    private bool playerInRange;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(true); // show "Press F"
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false); // hide prompt
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false); // hide once dialogue starts

            displayer.DisplayDialogue(dialogueObject, OnDialogueFinished);
        }
    }

    private void OnDialogueFinished()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
