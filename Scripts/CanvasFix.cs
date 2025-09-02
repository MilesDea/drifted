using UnityEngine;
using UnityEngine.UI;

public class CanvasFix : MonoBehaviour
{
    void Awake()
    {
        var canvas = GetComponent<Canvas>();
        if (canvas != null)
        {
            CanvasRenderer renderer = canvas.GetComponent<CanvasRenderer>();
            // Force channels back to default (usually Nothing)
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.None;
        }
    }
}
