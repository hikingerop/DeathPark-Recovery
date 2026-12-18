// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
using System;

public class LevelEventArgs : EventArgs
{
    public PlayerLevel playerLevel;

    // VA 0xE6B2DC
    public LevelEventArgs(PlayerLevel level)
    {
        playerLevel = level;
    }
}
