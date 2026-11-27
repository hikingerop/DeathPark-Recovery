// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EndMediumLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class EndMediumLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("End Medium", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5CE40
        get { return _info; }
    }

    // VA 0xE5CE48
    public EndMediumLevel(LevelInfo level) : base(level)
    {
    }
}
