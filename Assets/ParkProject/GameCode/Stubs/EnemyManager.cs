// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
using UnityEngine;

public class EnemyManager : ScriptableObject
{
    private Enemy _enemy;

    public void Remove()
    {
        // STUB (not recovered yet)
    }

    // VA 0xE5F7AC (recovered: "return _enemy;")
    public Enemy GetEnemy()
    {
        return _enemy;
    }
}
