// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
using System;

[Serializable]
public class PlayerLevel
{
    public LevelInfo level;

    public PlayerStartPoint startPoint;

    // VA 0xE3BC44
    public PlayerLevel(LevelInfo level, PlayerStartPoint startPoint)
    {
        this.level = level;
        this.startPoint = startPoint;
    }
}
