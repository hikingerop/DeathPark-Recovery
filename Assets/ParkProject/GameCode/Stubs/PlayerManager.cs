// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
using UnityEngine;

public class PlayerManager : ScriptableObject
{
    private Player _player;

    // VA 0xE6DC50 (recovered: "return _player;")
    public Player GetPlayer()
    {
        return _player;
    }

    public void SetActive(bool isActive)
    {
        // STUB (not recovered yet)
    }

    public void SetActiveOnlyCamera(bool isActive)
    {
        // STUB (not recovered yet)
    }

    public void MoveToObject(GameObject gameObject)
    {
        // STUB (not recovered yet)
    }

    // Name starts with Cyrillic U+0421 as in the metadata.
    public bool СheckVisible(GameObject target)
    {
        // STUB (not recovered yet)
        return false;
    }
}
