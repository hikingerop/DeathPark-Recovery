// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/ManualControlEnemyState.txt.
using UnityEngine;

public class ManualControlEnemyState : State<Enemy>
{
    private static ManualControlEnemyState _instanse;

    public static ManualControlEnemyState Instanse
    {
        // VA 0xE221F8
        get
        {
            if (_instanse == null)
            {
                new ManualControlEnemyState();
            }
            return _instanse;
        }
    }

    // VA 0xE2217C
    private ManualControlEnemyState()
    {
        if (_instanse == null)
        {
            _instanse = this;
        }
    }

    // VA 0xE2225C
    public override void EnterState(Enemy enemy)
    {
        Debug.Log("Враг вошёл в состояние ручного управления");
    }

    // VA 0xE222C4
    public override void UpdateState(Enemy enemy)
    {
    }

    // VA 0xE222C8
    public override void ExitState(Enemy enemy)
    {
        Debug.Log("Враг вышел из состояния ручного управления");
    }
}
