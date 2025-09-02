using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using TMPro;

public class DialogueDisplayer : MonoBehaviour
{
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private VideoPlayer videoPlayer; // Add this in inspector

    public void DisplayDialogue(DialogueObject dialogueObject, System.Action onFinished = null)
    {
        StartCoroutine(MoveThroughDialogue(dialogueObject, onFinished));
    }

    private IEnumerator MoveThroughDialogue(DialogueObject dialogueObject, System.Action onFinished)
    {
        dialogueBox.SetActive(true);

        for (int i = 0; i < dialogueObject.dialogueLines.Length; i++)
        {
            var line = dialogueObject.dialogueLines[i];

            if (line.isVideo && line.videoClip != null)
            {
                // Hide text
                dialogueText.gameObject.SetActive(false);

                // Play video
                videoPlayer.clip = line.videoClip;
                videoPlayer.gameObject.SetActive(true);
                videoPlayer.Play();

                // Wait until user clicks OR video ends
                yield return new WaitUntil(() => Input.GetMouseButtonDown(0) || !videoPlayer.isPlaying);

                videoPlayer.Stop();
                videoPlayer.gameObject.SetActive(false);
            }
            else
            {
                // Hide video
                videoPlayer.gameObject.SetActive(false);

                // Show text
                dialogueText.gameObject.SetActive(true);
                dialogueText.text = line.dialogue;

                // Wait for click
                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
                yield return null;
            }
        }

        dialogueBox.SetActive(false);
        onFinished?.Invoke();
    }
}
