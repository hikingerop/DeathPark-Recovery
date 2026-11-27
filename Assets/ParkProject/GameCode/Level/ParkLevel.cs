// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/ParkLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class ParkLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("Park", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5D7B0
        get { return _info; }
    }

    // VA 0xE5D2C4
    public ParkLevel(LevelInfo level) : base(level)
    {
    }
}
