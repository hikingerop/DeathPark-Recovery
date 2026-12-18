// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
public class SettingsManager
{
    // STUB: initialisation of the static instance not recovered yet.
    public static SettingsManager Instance { get; }

    public DifficultyType Difficulty { get; set; }

    public bool RateUsNever
    {
        // STUB (not recovered yet)
        get { return false; }
        set { }
    }

    public SkinType CurrentEnemySkin
    {
        // STUB (not recovered yet)
        get { return SkinType.Default; }
        set { }
    }

    public float TimeShowLoading { get; set; }

    public PaidSettings PaidSettings { get; set; }

    public bool ClownActive { get; set; }
}
