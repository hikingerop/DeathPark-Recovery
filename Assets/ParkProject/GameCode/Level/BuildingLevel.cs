// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/BuildingLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class BuildingLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("Main Building", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5C8B0
        get { return _info; }
    }

    // VA 0xE5C8B8
    public BuildingLevel(LevelInfo level) : base(level)
    {
    }
}
