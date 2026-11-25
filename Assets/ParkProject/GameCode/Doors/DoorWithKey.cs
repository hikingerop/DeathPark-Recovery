// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/DoorWithKey.txt. "VA" = virtual address in libil2cpp.so.
using System.Linq;
using UnityEngine;

public class DoorWithKey : InteractWithInventoryItem
{
    // VA 0xE287E4 (lambda <>c.<Start>b__0_0 VA 0xE28B50: x => x)
    public override void Start()
    {
        base.Start();
        if (usedList.All(x => x))
        {
            Unlock();
        }
    }

    // VA 0xE289D4
    public override bool Operate(InventoryCell item)
    {
        GameManager.Instance.Audio.Play("UseKey", gameObject, false);
        Unlock();
        usedList[0] = true;
        return true;
    }

    // VA 0xE28908: interface call IDoorActions.Unlock on GetComponent<IDoorActions>()
    private void Unlock()
    {
        IDoorActions door = GetComponent<IDoorActions>();
        if (door != null)
        {
            door.Unlock();
        }
    }
}
