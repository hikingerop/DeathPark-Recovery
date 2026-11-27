// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Enemy.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    private Player _player;

    private NavMeshAgent _agent;

    private EnemyEars _enemyEars;

    private Text _enemyDistanceMessage;

    private AnimatorClownSpeedController _animatorSpeedController;

    public Material clownIced;

    public SkinnedMeshRenderer meshRenderer;

    public EnemyLook enemyLook;

    public Animator animator;

    public float horizontalSpeed;

    // .ctor VA 0xE1F49C: 3.0, 3.0, 1.0
    public float speedSearch = 3f;

    public float searchTime = 3f;

    public float lookAroundPointTime = 1f;

    public bool canDead;

    public EnemySettings Settings
    {
        // VA 0xE1EBC4
        get;
        // VA 0xE1EBCC
        private set;
    }

    public Shelter ShelterWithPlayer
    {
        // VA 0xE1EBD4
        get;
        // VA 0xE1EBDC
        set;
    }

    public StateMachine<Enemy> StateMachine
    {
        // VA 0xE1EBE4
        get;
        // VA 0xE1EBEC
        set;
    }

    public Vector3 Position
    {
        // VA 0xE1EA3C
        get { return transform.position; }
    }

    public Vector3 PlayerPosition
    {
        // VA 0xE1EA5C
        get { return _player.transform.position; }
    }

    public Vector3 PlayerDirection
    {
        // VA 0xE1EA84
        get { return PlayerPosition - Position; }
    }

    public float DistanceToPlayer
    {
        // VA 0xE1EAC8
        get { return Vector3.Distance(Position, PlayerPosition); }
    }

    public float AttackDistance
    {
        // VA 0xE1EB70
        get { return 1.5f; }
    }

    public Vector3 Destination
    {
        // VA 0xE1EB78
        get { return _agent.destination; }
    }

    public bool IsDestination
    {
        // VA 0xE14478 (Vector2 equality inlined: squared difference < 9.9999994e-11)
        get { return new Vector2(Position.x, Position.z) == new Vector2(_agent.destination.x, _agent.destination.z); }
    }

    public bool IsStopped
    {
        // VA 0xE1EB90
        get { return _agent.isStopped; }
        // VA 0xE1EBA8
        set { _agent.isStopped = value; }
    }

    // VA 0xE1EBF4 (PlayerManager.GetPlayer() inlined: _player)
    private void Awake()
    {
        _player = GameManager.Instance.Player.GetPlayer();
        _agent = GetComponent<NavMeshAgent>();
        _enemyEars = GetComponent<EnemyEars>();
        StateMachine = new StateMachine<Enemy>(this);
        animator = GetComponent<Animator>();
        _animatorSpeedController = GetComponent<AnimatorClownSpeedController>();
    }

    // VA 0xE1ED58
    private void Update()
    {
        if (_player == null)
        {
            _player = GameManager.Instance.Player.GetPlayer();
        }
        if (_enemyDistanceMessage == null)
        {
            _enemyDistanceMessage = GameObject.FindGameObjectWithTag("EnemyDistanceMessage").GetComponent<Text>();
        }
        _enemyDistanceMessage.text = string.Format("Расстояние до врага: {0}", DistanceToPlayer);
        StateMachine.Update();
        animator.SetFloat("Speed", _agent.velocity.magnitude);
        // UNCERTAIN: velocity is read three times and the first value is unused; the expression form is assumed.
        Vector3 velocity = _agent.velocity;
        velocity = new Vector3(_agent.velocity.x, 0f, _agent.velocity.z);
        horizontalSpeed = velocity.magnitude;
    }

    // VA 0xE1F028
    public void SetSettings(EnemySettings settings)
    {
        Settings = settings;
    }

    // VA 0xE1D8B8
    public void SetSpeed(float speed)
    {
        if (_agent != null)
        {
            _agent.speed = speed;
        }
    }

    // VA 0xE1D950
    public void SetDestination(Vector3 target)
    {
        if (_agent.enabled)
        {
            _agent.SetDestination(target);
        }
    }

    // VA 0xE1F030
    public float GetSpeed()
    {
        if (_agent != null)
        {
            return _agent.speed;
        }
        return 0f;
    }

    // VA 0xE1F0B8
    public void SetAgentActive(bool isActive)
    {
        if (_agent != null)
        {
            _agent.enabled = isActive;
        }
    }

    // VA 0xE1F150
    public void SetAnimatorSpeedControllerActive(bool isActive)
    {
        _animatorSpeedController.enabled = isActive;
    }

    // VA 0xE1F16C
    public bool LookingAtPlayer()
    {
        return enemyLook.LookingAtPlayer();
    }

    // VA 0xE1F1F8 (EnemyEars.HearsPlayer() inlined: _isHearing)
    public bool HearsPlayer()
    {
        return _enemyEars.HearsPlayer();
    }

    // VA 0xE1F210 (closure <>c__DisplayClass53_0, lambda b__0 VA 0xE1F4B4: x => x.startPoint == startPoint)
    public void MoveToStartPoint(EnemyStartPoint startPoint)
    {
        EnemyLevelStart[] points = FindObjectsOfType<EnemyLevelStart>().Where(x => x.startPoint == startPoint).ToArray();
        EnemyLevelStart point = points[Random.Range(0, points.Length)];
        _agent.Warp(point.transform.position);
        transform.eulerAngles = point.transform.eulerAngles;
    }

    // VA 0xE1F3F4
    public void Scream()
    {
        StartCoroutine(PlayScream());
    }

    // VA 0xE1F414 (iterator <PlayScream>d__55, MoveNext VA 0xE1F4D8)
    private IEnumerator PlayScream()
    {
        animator.SetBool("Scream", true);
        yield return new WaitForSeconds(0.6f);
        GameManager.Instance.Audio.Play("ScreamLong", GameObject.FindWithTag("ClownScream"), false);
        yield return new WaitForSeconds(2.6f);
        animator.SetBool("Scream", false);
    }
}
