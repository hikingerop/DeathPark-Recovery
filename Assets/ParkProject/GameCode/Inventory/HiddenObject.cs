// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/HiddenObject.txt.
using UnityEngine;

public class HiddenObject
{
    public string name;

    public Sprite image;

    public string messageOnPickup;

    // VA 0xE2E004
    public HiddenObject(ItemData item)
    {
        name = item.name;
        image = item.image;
        messageOnPickup = item.messageOnPickup;
    }
}
