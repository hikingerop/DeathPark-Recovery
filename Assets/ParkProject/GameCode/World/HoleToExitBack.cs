// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/HoleToExitBack.txt.
using UnityEngine;

public class HoleToExitBack : MonoBehaviour
{
    public bool playerInTheHole;

    // VA 0xE3EAE0
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerInTheHole = true;
        }
    }

    // VA 0xE3EB48
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerInTheHole = false;
        }
    }
}
