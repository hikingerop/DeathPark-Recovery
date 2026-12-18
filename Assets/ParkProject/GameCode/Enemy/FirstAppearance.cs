// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/FirstAppearance.txt.
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class FirstAppearance : MonoBehaviour
{
    private bool _isQuitting;

    private bool _isSkip;

    public Transform startPoint;

    public Transform endPoint;

    public PlayableDirector director;

    public Button skip;

    // VA 0xE1DA04
    private void Start()
    {
        director.stopped += CutsceneStopped;
        skip.onClick.AddListener(OnSkipClick);
    }

    // VA 0xE1DAF8
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE1DB04
    private void OnEnable()
    {
        EventManager.Instance.StartListening<InventoryCell>(EventsNames.Game.AFTER_TAKE_ITEM, OnAfterTakeItem);
    }

    // VA 0xE1DC44
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        EventManager.Instance.StopListening<InventoryCell>(EventsNames.Game.AFTER_TAKE_ITEM, OnAfterTakeItem);
    }

    // VA 0xE1DD9C (EnemyManager.GetEnemy() inlined: _enemy)
    private void OnAfterTakeItem(InventoryCell item)
    {
        if (item.name != "Boards" && item.name != "Ticket")
        {
            return;
        }
        if (GameManager.Instance.Enemy.GetEnemy() != null)
        {
            return;
        }
        GameManager.Instance.Enemy.CreateForCutscene(startPoint, LocationType.Park);
        GameManager.Instance.Enemy.SetDestination(endPoint.position);
        GameManager.Instance.Player.SetActiveOnlyCamera(false);
        director.Play();
    }

    // VA 0xE1DF18 (EnemyManager.GetEnemy() inlined: _enemy)
    private void CutsceneStopped(PlayableDirector obj)
    {
        GameManager.Instance.Enemy.GetEnemy().StateMachine.ChangeState(PatrolEnemyState.Instanse);
        if (!_isSkip)
        {
            GameManager.Instance.Player.SetActiveOnlyCamera(true);
        }
        ProgressManager.Instance.PlayerInfo.PickedUpBoards = true;
        if (GameManager.Instance.Enemy.Off())
        {
            EventManager.Instance.SendEvent(EventsNames.Game.CHANGE_ACTIVE_ENEMY, false);
        }
        EventManager.Instance.SendEvent(EventsNames.UI.VISIBLE_HINT_TRAINING, true);
        EventManager.Instance.SendEvent(EventsNames.Game.TRAIN_HINT, true);
        _isSkip = false;
    }

    // VA 0xE1E298 (PlayableAsset.duration is a virtual call)
    private void OnSkipClick()
    {
        _isSkip = true;
        director.time = director.playableAsset.duration;
        GameManager.Instance.Player.SetActiveOnlyCamera(true);
        skip.gameObject.SetActive(false);
    }
}
