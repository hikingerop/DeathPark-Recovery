// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EndGoodLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class EndGoodLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("End Good", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5CD2C
        get { return _info; }
    }

    // VA 0xE5CD34
    public EndGoodLevel(LevelInfo level) : base(level)
    {
    }
}
