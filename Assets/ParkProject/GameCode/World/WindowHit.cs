// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/WindowHit.txt.
using UnityEngine;

public class WindowHit : Screamer
{
    public GameObject window;

    // VA 0xE874F4
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag != "Player")
        {
            return;
        }
        if (usedList[0])
        {
            return;
        }
        GameManager.Instance.Audio.Play("WindowHit", window, false);
        usedList[0] = true;
        SaveChanges();
    }
}
