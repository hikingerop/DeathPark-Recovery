// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
public class ProgressManager
{
    public static ProgressManager Instance { get; private set; }

    public PlayerProgress PlayerInfo { get; private set; }

    public ProgressInfo GetInventoryObject(string name)
    {
        // STUB (not recovered yet)
        return null;
    }

    public void AddInventoryObject(string name, ProgressInfo info)
    {
        // STUB (not recovered yet)
    }

    public ProgressInfo GetInteractableObject(string name)
    {
        // STUB (not recovered yet)
        return null;
    }

    public void AddInteractableObject(string name, ProgressInfo info)
    {
        // STUB (not recovered yet)
    }
}
