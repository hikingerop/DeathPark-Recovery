// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/LevelBase.txt.
using System.Collections.Generic;

public abstract class LevelBase
{
    public LevelInfo Level
    {
        // VA 0xE5D068
        get;
    }

    public bool DontUnload
    {
        // VA 0xE5D070
        get;
    }

    public abstract List<SceneInfo> Scenes { get; }

    // VA 0xE5C9C4
    protected LevelBase(LevelInfo level)
    {
        Level = level;
        DontUnload = false;
    }

    // VA 0xE5C880
    protected LevelBase(LevelInfo level, bool dontUnload)
    {
        Level = level;
        DontUnload = dontUnload;
    }

    // VA 0xE5D078
    public static LevelBase GetLevel(LevelInfo level)
    {
        switch (level)
        {
            case LevelInfo.Park: return new ParkLevel(LevelInfo.Park);
            case LevelInfo.Building: return new BuildingLevel(LevelInfo.Building);
            case LevelInfo.Labyrinth: return new LabyrinthLevel(LevelInfo.Labyrinth);
            case LevelInfo.Tent: return new TentLevel(LevelInfo.Tent);
            case LevelInfo.Bedroom: return new BedroomLevel(LevelInfo.Bedroom);
            case LevelInfo.EndGood: return new EndGoodLevel(LevelInfo.EndGood);
            case LevelInfo.EndMedium: return new EndMediumLevel(LevelInfo.EndMedium);
            case LevelInfo.EndBad: return new EndBadLevel(LevelInfo.EndBad);
            case LevelInfo.EndBonusJack: return new EndBonusJackLevel(LevelInfo.EndBonusJack);
            case LevelInfo.EndEasyAfterGhost: return new EndEasyAfterGhostLevel(LevelInfo.EndEasyAfterGhost);
            default: return null;
        }
    }

    // VA 0xE5D4DC
    public static IList<LevelBase> GetAllLevels()
    {
        return new List<LevelBase>
        {
            new ParkLevel(LevelInfo.Park),
            new BuildingLevel(LevelInfo.Building),
            new LabyrinthLevel(LevelInfo.Labyrinth),
            new TentLevel(LevelInfo.Tent),
            new BedroomLevel(LevelInfo.Bedroom),
            new EndGoodLevel(LevelInfo.EndGood),
            new EndMediumLevel(LevelInfo.EndMedium),
            new EndBadLevel(LevelInfo.EndBad),
            new EndBonusJackLevel(LevelInfo.EndBonusJack),
            new EndEasyAfterGhostLevel(LevelInfo.EndEasyAfterGhost)
        };
    }
}
