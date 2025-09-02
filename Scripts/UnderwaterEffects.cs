using UnityEngine;

public class UnderwaterEffects : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        RenderSettings.fog = true;

    }
    private void OnTriggerExit(Collider other)
    {
        RenderSettings.fog = false;
    }

}
