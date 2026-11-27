// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
public class LoadingEventParams
{
    public bool isActive;

    public LevelInfo level;

    // VA 0xE16938
    public LoadingEventParams(bool isActive, LevelInfo level)
    {
        this.isActive = isActive;
        this.level = level;
    }

    // VA 0xE16968
    public LoadingEventParams(bool isActive)
    {
        this.isActive = isActive;
    }
}
