// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/LabyrinthLevel.txt (the field initialiser runs before the base .ctor).
using System.Collections.Generic;

public class LabyrinthLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("Labirinth", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5CF54
        get { return _info; }
    }

    // VA 0xE5CF5C
    public LabyrinthLevel(LevelInfo level) : base(level)
    {
    }
}
