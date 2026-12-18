// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EndBonusJackLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class EndBonusJackLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("End Bonus Jack", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5CB04
        get { return _info; }
    }

    // VA 0xE5CB0C
    public EndBonusJackLevel(LevelInfo level) : base(level)
    {
    }
}
