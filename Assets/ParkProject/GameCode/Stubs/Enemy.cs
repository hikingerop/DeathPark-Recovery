// STUB (not recovered yet). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered door/key/trigger code; other members and method bodies are NOT recovered.
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent _agent; // 0x28

    public bool canDead; // 0x78

    public Shelter ShelterWithPlayer { get; set; }

    public bool LookingAtPlayer()
    {
        // STUB (not recovered yet)
        return false;
    }

    public Vector3 Position
    {
        // VA 0xE1EA3C (recovered: transform.position)
        get { return transform.position; }
    }

    public bool IsStopped
    {
        // STUB (getter not recovered yet)
        get { return _agent.isStopped; }
        // VA 0xE1EBA8 (recovered: _agent.isStopped = value)
        set { _agent.isStopped = value; }
    }
}
