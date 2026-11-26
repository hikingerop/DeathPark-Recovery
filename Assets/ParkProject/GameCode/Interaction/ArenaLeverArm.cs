// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/ArenaLeverArm.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public class ArenaLeverArm : MonoBehaviour, IInteractiveItem, IInteractable
{
    private Quaternion _offPosition;

    private Quaternion _onPosition;

    private float _durationLever = 1.5f;

    private float _durationOn = 0.35f;

    private float _durationOff = 1.5f;

    private float _angle = -75f;

    private bool _canUse = true;

    public string soundDown;

    public string soundUp;

    public PlayableDirector director;

    public PlayableDirector directorPenny;

    public GameObject clownInCage;

    public GameObject pennyInCage;

    public ArenaLeverArm doorCage1;

    public ArenaLeverArm doorCage2;

    public Transform target;

    private Vector3 _targetOffPosition;

    private Vector3 _targetOnPosition;

    public float distance;

    public bool TurnedOn
    {
        // VA 0xE122A0
        get;
        // VA 0xE122A8
        private set;
    }

    // VA 0xE122B0
    private void Awake()
    {
        _offPosition = transform.rotation;
        // Operand order verified by emulating the inlined quaternion product (tools/il2cpp_scripts/emu_quatmul.py).
        _onPosition = transform.rotation * Quaternion.Euler(Vector3.forward * _angle);
        _targetOffPosition = target.position;
        _targetOnPosition = target.position + Vector3.down * distance;
        if (director != null)
        {
            director.stopped += CutsceneStopped;
            directorPenny.stopped += CutsceneStopped;
        }
    }

    // VA 0xE125AC
    private void OnEnable()
    {
        transform.rotation = _offPosition;
        target.position = _targetOffPosition;
        TurnedOn = false;
        _canUse = true;
    }

    // VA 0xE12600
    public void Operate()
    {
        if (!_canUse)
        {
            return;
        }
        if (TurnedOn)
        {
            TurnOff();
            TurnedOn = false;
            Debug.Log("Отжал рычаг");
            return;
        }
        if (doorCage1 != null && !doorCage1.TurnedOn)
        {
            return;
        }
        if (doorCage2 != null && !doorCage2.TurnedOn)
        {
            return;
        }
        Debug.Log("Нажал рычаг");
        // EnemyManager.GetEnemy() (VA 0xE5F7AC, "return _enemy;") is inlined in the native code.
        if (GameManager.Instance.Enemy.GetEnemy().canDead && director != null)
        {
            GameManager.Instance.Enemy.Remove();
            GameManager.Instance.Player.SetActiveOnlyCamera(false);
            if (SettingsManager.Instance.CurrentEnemySkin == SkinType.Pennywise)
            {
                pennyInCage.SetActive(true);
                directorPenny.Play();
            }
            else
            {
                clownInCage.SetActive(true);
                director.Play();
            }
        }
        else
        {
            TurnOn();
        }
        TurnedOn = true;
    }

    // VA 0xE1296C
    public void TurnOn()
    {
        StartCoroutine(TurnOnCoroutine());
        GameManager.Instance.Audio.Play("LeverDown", gameObject, false);
    }

    // VA 0xE12A10 (iterator <TurnOnCoroutine>d__27, MoveNext VA 0xE12F94)
    private IEnumerator TurnOnCoroutine()
    {
        _canUse = false;
        float elapsed = 0f;
        GameManager.Instance.Audio.Play(soundDown, target.gameObject, false);
        while (elapsed < _durationLever)
        {
            transform.rotation = Quaternion.Slerp(_offPosition, _onPosition, elapsed / _durationLever);
            target.position = Vector3.Slerp(_targetOffPosition, _targetOnPosition, elapsed / _durationOn);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = _onPosition;
        _canUse = true;
        if (GameManager.Instance.Enemy.GetEnemy().canDead)
        {
            target.GetComponent<NavMeshObstacle>().carving = true;
        }
    }

    // VA 0xE128C8
    public void TurnOff()
    {
        StartCoroutine(TurnOffCoroutine());
        GameManager.Instance.Audio.Play("LeverUp", gameObject, false);
    }

    // VA 0xE12A98 (iterator <TurnOffCoroutine>d__29, MoveNext VA 0xE12D60)
    private IEnumerator TurnOffCoroutine()
    {
        _canUse = false;
        float elapsed = 0f;
        GameManager.Instance.Audio.Play(soundUp, target.gameObject, false);
        while (elapsed < _durationLever)
        {
            transform.rotation = Quaternion.Slerp(_onPosition, _offPosition, elapsed / _durationLever);
            target.position = Vector3.Slerp(_targetOnPosition, _targetOffPosition, elapsed / _durationOff);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = _offPosition;
        _canUse = true;
        target.GetComponent<NavMeshObstacle>().carving = false;
    }

    // VA 0xE12B20
    private void CutsceneStopped(PlayableDirector obj)
    {
        GameManager.Instance.Player.SetActiveOnlyCamera(true);
        transform.rotation = _onPosition;
        clownInCage.SetActive(false);
        pennyInCage.SetActive(false);
        ProgressManager.Instance.PlayerInfo.KilledClown = true;
        ProgressManager.Instance.PlayerInfo.Lives++;
        EventManager.Instance.SendEvent(EventsNames.Player.DIES);
        Time.fixedDeltaTime = 0.02f;
    }
}
