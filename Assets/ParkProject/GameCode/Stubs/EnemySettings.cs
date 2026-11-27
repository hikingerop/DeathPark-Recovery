// STUB (partially recovered; the enemy settings classes are not assigned). Exact metadata declaration.
// Translated: .ctor (VA 0xE881B8), SettingsType. NOT recovered: GetSettings (VA 0xE88788) creates one of six
// location subclasses from a TypeInfo table at 0x1D22A90 that is not resolved yet.
public abstract class EnemySettings
{
    public LocationType SettingsType
    {
        // VA 0xE88780
        get;
    }

    public abstract float LookDistance { get; }

    public abstract float LookAngle { get; }

    public abstract float StepsDistance { get; }

    public abstract float SpeedPatrol { get; }

    public abstract float SpeedHunting { get; }

    // VA 0xE881B8
    public EnemySettings(LocationType settingsType)
    {
        SettingsType = settingsType;
    }

    // VA 0xE88788
    public static EnemySettings GetSettings(LocationType settingsType)
    {
        // STUB (not recovered yet)
        return null;
    }
}
