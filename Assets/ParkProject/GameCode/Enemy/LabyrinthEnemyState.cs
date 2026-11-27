// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/LabyrinthEnemyState.txt.
using UnityEngine;

public class LabyrinthEnemyState : State<Enemy>
{
    private static LabyrinthEnemyState _instanse;

    public static LabyrinthEnemyState Instanse
    {
        // VA 0xE1E990
        get
        {
            if (_instanse == null)
            {
                new LabyrinthEnemyState();
            }
            return _instanse;
        }
    }

    // VA 0xE21F90
    private LabyrinthEnemyState()
    {
        if (_instanse == null)
        {
            _instanse = this;
        }
    }

    // VA 0xE2200C
    public override void EnterState(Enemy enemy)
    {
        Debug.Log("Враг вошёл в состояние погони в лабиринте");
    }

    // VA 0xE22074 (Enemy.LookingAtPlayer inlined)
    public override void UpdateState(Enemy enemy)
    {
        enemy.SetDestination(enemy.PlayerPosition);
        if (enemy.LookingAtPlayer() && enemy.DistanceToPlayer <= 1.5f)
        {
            enemy.StateMachine.ChangeState(AttackEnemyState.Instanse);
        }
    }

    // VA 0xE22114
    public override void ExitState(Enemy enemy)
    {
        Debug.Log("Враг вышел из состояния погони в лабиринте");
    }
}
