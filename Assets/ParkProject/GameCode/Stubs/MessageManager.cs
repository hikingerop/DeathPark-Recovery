// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
public class MessageManager
{
    // STUB: initialisation of the static instance (.cctor) not recovered yet.
    public static MessageManager Instance { get; } = new MessageManager();

    private float _defaultDuration;

    // VA 0xE543A4 (recovered: forwards to the (string, float) overload with _defaultDuration)
    public void ShowMessageWithDuration(string phraseName)
    {
        ShowMessageWithDuration(phraseName, _defaultDuration);
    }

    public void ShowMessageWithDuration(string phraseName, float duration)
    {
        // STUB (not recovered yet)
    }
}
