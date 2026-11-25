using UnityEngine;

// The editor assigns its PostProcessLayer, a Behaviour. The runtime toggle
// needs only enabled, so it does not require a direct package reference.
public sealed class ParkStage304Toggle : MonoBehaviour
{
    public Behaviour postLayer;

    void Update()
    {
        if (postLayer != null && Input.GetKeyDown(KeyCode.F7))
            postLayer.enabled = !postLayer.enabled;
    }

    void OnGUI()
    {
        if (postLayer != null)
        {
            if (GUI.Button(new Rect(12, 12, 230, 44), postLayer.enabled ? "PPv2 ON [F7]" : "PPv2 OFF [F7]"))
                postLayer.enabled = !postLayer.enabled;
        }
        else
        {
            GUI.Label(new Rect(12, 12, 230, 44), "PPv2 layer not assigned");
        }
        if (GUI.Button(new Rect(12, 60, 230, 44), RenderSettings.fog ? "Linear fog ON" : "Linear fog OFF"))
            RenderSettings.fog = !RenderSettings.fog;
    }
}
