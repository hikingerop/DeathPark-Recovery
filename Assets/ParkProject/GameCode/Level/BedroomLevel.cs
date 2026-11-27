// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/BedroomLevel.txt (the field initialiser runs before the base .ctor; the base .ctor sets DontUnload = true).
using System.Collections.Generic;

public class BedroomLevel : LevelBase
{
    private List<SceneInfo> _info = new List<SceneInfo> { new SceneInfo("Bedroom", true) };

    public override List<SceneInfo> Scenes
    {
        // VA 0xE5C73C
        get { return _info; }
    }

    // VA 0xE5C744
    public BedroomLevel(LevelInfo level) : base(level, true)
    {
    }
}
