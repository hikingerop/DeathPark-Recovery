// STUB (partially recovered; the player settings classes are not assigned). Exact metadata declaration.
// Translated: .ctor (VA 0xE88500), SettingsType. NOT recovered: GetSettings (VA 0xE88B90) creates one of six
// location subclasses from a TypeInfo table at 0x1D22AC0 that is not resolved yet.
public abstract class PlayerSettings
{
    public LocationType SettingsType
    {
        // VA 0xE88B88
        get;
    }

    public abstract float LookDistance { get; }

    public abstract float StepsDistance { get; }

    public abstract float HearbeatDistance { get; }

    // VA 0xE88500
    public PlayerSettings(LocationType settingsType)
    {
        SettingsType = settingsType;
    }

    // VA 0xE88B90
    public static PlayerSettings GetSettings(LocationType settingsType)
    {
        // STUB (not recovered yet)
        return null;
    }
}
