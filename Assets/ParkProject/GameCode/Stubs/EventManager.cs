// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
using System;

public class EventManager
{
    // STUB: initialisation of the static instance (.cctor) not recovered yet.
    public static EventManager Instance { get; } = new EventManager();

    private EventManager()
    {
    }

    public void StartListening(string eventName, Action listener)
    {
        // STUB (not recovered yet)
    }

    public void StopListening(string eventName, Action listener)
    {
        // STUB (not recovered yet)
    }

    public void SendEvent(string eventName)
    {
        // STUB (not recovered yet)
    }

    public void StartListening<T>(string eventName, Action<T> listener)
    {
        // STUB (not recovered yet)
    }

    public void StopListening<T>(string eventName, Action<T> listener)
    {
        // STUB (not recovered yet)
    }

    public void SendEvent<T>(string eventName, T eventParam)
    {
        // STUB (not recovered yet)
    }
}
