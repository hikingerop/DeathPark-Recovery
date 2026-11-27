// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/FiveRoomsOnTrigger.txt.
using UnityEngine;

public class FiveRoomsOnTrigger : MonoBehaviour
{
    public GameObject fiveRooms;

    // VA 0xE17E58
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            fiveRooms.SetActive(true);
        }
    }
}
