// Stage37.1 game code recovery (RECOVERED from libil2cpp.so + metadata, Assembly-CSharp).
using System;

public class InventoryEventArgs : EventArgs
{
    public InventoryCell Item;

    // VA 0xE374A8
    public InventoryEventArgs(InventoryCell item)
    {
        Item = item;
    }
}
