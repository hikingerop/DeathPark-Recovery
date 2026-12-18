// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EndBadLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class EndBadLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("End Bad", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5C9F0
        get { return _info; }
    }

    // VA 0xE5C9F8
    public EndBadLevel(LevelInfo level) : base(level)
    {
    }
}
