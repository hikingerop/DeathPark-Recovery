// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/SearchEnemyState.txt.
using UnityEngine;

public class SearchEnemyState : State<Enemy>
{
    private float _startSearch;

    private static SearchEnemyState _instanse;

    public static SearchEnemyState Instanse
    {
        // VA 0xE21E90
        get
        {
            if (_instanse == null)
            {
                new SearchEnemyState();
            }
            return _instanse;
        }
    }

    // VA 0xE22D08
    private SearchEnemyState()
    {
        if (_instanse == null)
        {
            _instanse = this;
        }
    }

    // VA 0xE22D84
    public override void EnterState(Enemy enemy)
    {
        Debug.Log("Враг вошёл в состояние поиска");
        enemy.SetSpeed(enemy.speedSearch);
        enemy.animator.SetBool("LookAround", true);
        _startSearch = Time.time;
    }

    // VA 0xE22E4C (Enemy.LookingAtPlayer and Enemy.HearsPlayer inlined)
    public override void UpdateState(Enemy enemy)
    {
        if ((enemy.LookingAtPlayer() || enemy.HearsPlayer()) && SettingsManager.Instance.Difficulty != DifficultyType.Ghost)
        {
            enemy.StateMachine.ChangeState(HuntingEnemyState.Instanse);
        }
        else if (Time.time - _startSearch > enemy.searchTime)
        {
            enemy.StateMachine.ChangeState(PatrolEnemyState.Instanse);
        }
    }

    // VA 0xE22F7C
    public override void ExitState(Enemy enemy)
    {
        Debug.Log("Враг вышел из состояния поиска");
        enemy.animator.SetBool("LookAround", false);
    }
}
