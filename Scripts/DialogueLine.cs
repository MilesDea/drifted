using UnityEngine;
using UnityEngine.Video; // ✅ this line is required

[System.Serializable]
public class DialogueLine
{
    [TextArea]
    public string dialogue;

    public VideoClip videoClip;   // Optional video
    public bool isVideo;          // Toggle: is this line a video?
}
