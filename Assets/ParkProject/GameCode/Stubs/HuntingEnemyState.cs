// STUB (not recovered yet; the enemy AI states are not assigned). Exact metadata name of the singleton accessor;
// the state bodies are NOT recovered.
public class HuntingEnemyState : State<Enemy>
{
    private static HuntingEnemyState _instanse;

    public static HuntingEnemyState Instanse
    {
        get
        {
            if (_instanse == null)
            {
                _instanse = new HuntingEnemyState();
            }
            return _instanse;
        }
    }

    public override void EnterState(Enemy enemy)
    {
        // STUB (not recovered yet)
    }

    public override void UpdateState(Enemy enemy)
    {
        // STUB (not recovered yet)
    }

    public override void ExitState(Enemy enemy)
    {
        // STUB (not recovered yet)
    }
}
