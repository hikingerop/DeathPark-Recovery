// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/TargetTrigger.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

public class TargetTrigger : MonoBehaviour
{
    public string target;

    // VA 0xE44148
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            GameManager.Instance.Target.Done(target);
        }
    }
}
