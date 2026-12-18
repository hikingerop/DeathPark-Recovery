// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/CageTrigger.txt.
using UnityEngine;

public class CageTrigger : MonoBehaviour
{
    public bool playerInside;

    public GameObject battleObjects;

    // VA 0xE420B8
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInside = true;
        }
    }

    // VA 0xE42128
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInside = false;
        }
    }

    // VA 0xE42194
    public void ShowCage()
    {
        battleObjects.SetActive(true);
    }

    // VA 0xE421B0
    public void HideCage()
    {
        battleObjects.SetActive(false);
    }
}
