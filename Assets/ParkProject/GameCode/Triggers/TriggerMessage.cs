// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/TriggerMessage.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

public class TriggerMessage : MonoBehaviour
{
    public string phraseName;

    // VA 0xE41FD0 (string comparison of other.tag, not CompareTag)
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            MessageManager.Instance.ShowMessageWithDuration(phraseName);
        }
    }
}
