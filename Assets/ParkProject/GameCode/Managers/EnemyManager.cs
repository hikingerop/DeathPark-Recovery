// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyManager.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyManager", menuName = "Managers/Enemy manager")]
public class EnemyManager : ScriptableObject
{
    private Enemy _enemy;

    private bool _isQuitting;

    public GameObject enemyPrefab;

    public GameObject pennywisePrefab;

    // VA 0xE5F004 (SettingsManager.PaidSettings.ClownControl, SettingsManager.ClownActive)
    public bool Off()
    {
        if (!SettingsManager.Instance.PaidSettings.ClownControl)
        {
            return false;
        }
        return !SettingsManager.Instance.ClownActive;
    }

    // VA 0xE5F100
    public Enemy Create(EnemyStartPoint startPoint, LocationType settingsType)
    {
        if (_enemy != null)
        {
            Destroy(_enemy.gameObject);
        }
        _enemy = Instantiate(GetCurrentSkin()).GetComponent<Enemy>();
        _enemy.SetSettings(EnemySettings.GetSettings(settingsType));
        _enemy.MoveToStartPoint(startPoint);
        _enemy.StateMachine.ChangeState(PatrolEnemyState.Instanse);
        if (Off())
        {
            _enemy.gameObject.SetActive(false);
        }
        return _enemy;
    }

    // VA 0xE5F2C0
    private GameObject GetCurrentSkin()
    {
        if (SettingsManager.Instance.CurrentEnemySkin == SkinType.Pennywise)
        {
            return pennywisePrefab;
        }
        return enemyPrefab;
    }

    // VA 0xE5F370
    public Enemy CreateForCutscene(Transform pointRespawn, LocationType settingsType = LocationType.Default)
    {
        if (_enemy != null)
        {
            Destroy(_enemy.gameObject);
        }
        _enemy = Instantiate(GetCurrentSkin(), pointRespawn.position, pointRespawn.rotation).GetComponent<Enemy>();
        _enemy.SetSettings(EnemySettings.GetSettings(settingsType));
        _enemy.StateMachine.ChangeState(ManualControlEnemyState.Instanse);
        return _enemy;
    }

    // VA 0xE5F56C
    public Enemy CreateForCutscene(EnemyStartPoint startPoint, LocationType settingsType = LocationType.Default)
    {
        if (_enemy != null)
        {
            Destroy(_enemy.gameObject);
        }
        _enemy = Instantiate(GetCurrentSkin()).GetComponent<Enemy>();
        _enemy.SetSettings(EnemySettings.GetSettings(settingsType));
        _enemy.MoveToStartPoint(startPoint);
        _enemy.StateMachine.ChangeState(ManualControlEnemyState.Instanse);
        return _enemy;
    }

    // VA 0xE5F704
    public void Remove()
    {
        if (_enemy != null)
        {
            Destroy(_enemy.gameObject);
        }
    }

    // VA 0xE5F7AC
    public Enemy GetEnemy()
    {
        return _enemy;
    }

    // VA 0xE5F7B4 (raw null check)
    public void SetDestination(Vector3 target)
    {
        if ((object)_enemy != null)
        {
            _enemy.SetDestination(target);
        }
    }

    // VA 0xE5F7C8 (raw null check)
    public void Scream()
    {
        if ((object)_enemy != null)
        {
            _enemy.Scream();
        }
    }

    // VA 0xE5F7DC
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE5F7E8
    private void OnEnable()
    {
        Debug.Log("EnemyManager подписка на события");
        EventManager.Instance.StartListening(EventsNames.Player.DIES, OnPlayerDies);
        EventManager.Instance.StartListening<bool>(EventsNames.Game.CHANGE_ACTIVE_ENEMY, OnChangeActive);
    }

    // VA 0xE5FA18
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        Debug.Log("EnemyManager отписка от событий");
        EventManager.Instance.StopListening(EventsNames.Player.DIES, OnPlayerDies);
        EventManager.Instance.StopListening<bool>(EventsNames.Game.CHANGE_ACTIVE_ENEMY, OnChangeActive);
    }

    // VA 0xE5FC64
    private void OnChangeActive(bool isActive)
    {
        if (_enemy == null)
        {
            return;
        }
        _enemy.gameObject.SetActive(isActive);
        if (!isActive)
        {
            return;
        }
        _enemy.StateMachine.ChangeState(SearchEnemyState.Instanse);
        _enemy.clownIced.color = new Color(1f, 1f, 1f, 1f);
        _enemy.animator.speed = 1f;
        _enemy.SetAgentActive(true);
    }

    // VA 0xE5FDA0
    private void OnPlayerDies()
    {
        Remove();
    }
}
