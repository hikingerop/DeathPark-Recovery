// Stage37.1 game code recovery (RECOVERED from libil2cpp.so + metadata, Assembly-CSharp).
using System;

public class LeverEventArgs : EventArgs
{
    public LeverType LeverType;

    // VA 0xE33670
    public LeverEventArgs(LeverType leverType)
    {
        LeverType = leverType;
    }
}
