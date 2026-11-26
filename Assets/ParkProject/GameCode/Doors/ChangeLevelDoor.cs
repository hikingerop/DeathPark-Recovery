// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/ChangeLevelDoor.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

public class ChangeLevelDoor : MonoBehaviour, IDoorActions
{
    public LevelInfo nextLevel;

    public PlayerStartPoint playerStartPoint;

    public bool Locked;

    // VA 0xE2EFA0
    public void Unlock()
    {
        Locked = false;
        Door door = GetComponent<Door>();
        if (door != null)
        {
            Destroy(door);
        }
    }
}
