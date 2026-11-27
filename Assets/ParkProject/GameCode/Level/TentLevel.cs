// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/TentLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class TentLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("Main Tent", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5D7D8
        get { return _info; }
    }

    // VA 0xE5D3D0
    public TentLevel(LevelInfo level) : base(level)
    {
    }
}
