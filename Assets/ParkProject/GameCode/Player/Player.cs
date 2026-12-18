// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Player.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    private CharacterController _charController;

    private Animator _animator;

    private Camera _camera;

    private Light _flashlight;

    private Shelter _possibleShelter;

    private Shelter _currentShelter;

    // .ctor VA 0xE3B1A8: field initialisers below
    private float _sitHeight = 0.7f;

    private Vector3 _sitCenter = new Vector3(0f, 0.46f, 0.18f);

    private float _sitRadius = 0.46f;

    private float _defautHeight = 1.45f;

    private float _defaultRadius = 0.33f;

    private Vector3 _defaultCenter = new Vector3(0f, 0.77f, 0.08f);

    private float _distanceToStand = 1f;

    private SoundSphere _soundSphere;

    public float horizontalSpeed;

    public bool right;

    public bool left;

    public bool up;

    public bool down;

    public float speed = 4.5f;

    public float speedBack = 3.5f;

    public float speedSide = 2.5f;

    public float speedSitting = 2f;

    public float gravity = -9.8f;

    public float pushForce = 3f;

    public WeaponObject[] weapons;

    public bool IsSitting
    {
        // VA 0xE3979C
        get;
        // VA 0xE397A4
        private set;
    }

    public bool IsHidding
    {
        // VA 0xE397AC
        get;
        // VA 0xE397B4
        private set;
    }

    public bool IsActive
    {
        // VA 0xE397BC
        get;
        // VA 0xE397C4
        private set;
    }

    public bool FlashlightOn
    {
        // VA 0xE397CC
        get;
        // VA 0xE397D4
        private set;
    }

    public PlayerSettings Settings
    {
        // VA 0xE397DC
        get;
        // VA 0xE397E4
        private set;
    }

    public PlayerStartPoint? SavePoint
    {
        // VA 0xE397EC
        get;
        // VA 0xE397F4
        private set;
    }

    public IWeapon Weapon
    {
        // VA 0xE397FC
        get;
        // VA 0xE39804
        private set;
    }

    // VA 0xE3980C
    private void Awake()
    {
        _charController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _camera = GetComponentInChildren<Camera>();
        _flashlight = GetComponentInChildren<Light>();
        _soundSphere = GetComponentInChildren<SoundSphere>();
    }

    // VA 0xE3992C
    public void SetActive(bool isActive, bool onlyCamera = false)
    {
        IsActive = isActive;
        _camera.enabled = isActive;
        _camera.GetComponent<AudioListener>().enabled = isActive;
        _charController.Move(Vector3.zero);
        _charController.enabled = IsActive;
        if (!onlyCamera)
        {
            gameObject.GetComponentInChildren<SkinnedMeshRenderer>().enabled = IsActive;
        }
        EventManager.Instance.SendEvent(EventsNames.Player.ACTIVE, IsActive);
    }

    // VA 0xE39B34
    public void SetActiveShelter(bool isActive)
    {
        _currentShelter.SetActiveCamera(isActive);
    }

    // VA 0xE39B4C
    public void SetSettings(PlayerSettings settings)
    {
        Settings = settings;
        UpdateSettings();
    }

    // VA 0xE39B54 (virtual calls: PlayerSettings vtable slot 5 = StepsDistance, slot 4 = LookDistance)
    private void UpdateSettings()
    {
        _soundSphere.sphereRadius = Settings.StepsDistance;
        _camera.farClipPlane = Settings.LookDistance;
    }

    // VA 0xE39BB4
    public void SetWeapon(WeaponType type)
    {
        foreach (WeaponObject weapon in weapons)
        {
            if (weapon.WeaponType == type)
            {
                weapon.gameObject.SetActive(true);
                Weapon = weapon;
                return;
            }
        }
    }

    // VA 0xE39C60
    public void RemoveWeapons()
    {
        Weapon = null;
        foreach (WeaponObject weapon in weapons)
        {
            weapon.gameObject.SetActive(false);
        }
    }

    // VA 0xE39CD4 (ClearCross and SetCrossVer are inlined here)
    public void Move(float deltaX, float deltaZ)
    {
        Vector3 moveDirection = Vector3.zero;
        if (_charController.enabled)
        {
            float currentSpeed = GetCurrentSpeed(deltaX, deltaZ);
            moveDirection = new Vector3(deltaX * currentSpeed, 0f, deltaZ * currentSpeed);
            moveDirection = Vector3.ClampMagnitude(moveDirection, currentSpeed);
            moveDirection.y = gravity;
            moveDirection *= Time.deltaTime;
            moveDirection = transform.TransformDirection(moveDirection);
        }
        _charController.Move(moveDirection);
        // UNCERTAIN: velocity is read three times and the first value is unused; the expression form is assumed.
        Vector3 velocity = _charController.velocity;
        velocity = new Vector3(_charController.velocity.x, 0f, _charController.velocity.z);
        ClearCross();
        horizontalSpeed = velocity.magnitude;
        _animator.SetBool("Right", false);
        _animator.SetBool("Left", false);
        if (horizontalSpeed > 0.1f)
        {
            if (Mathf.Abs(deltaX) >= Mathf.Abs(deltaZ))
            {
                if (Mathf.Abs(deltaX) > 0.01f)
                {
                    SetCrossHor(deltaX >= 0f);
                    _animator.SetFloat("Speed", horizontalSpeed);
                }
            }
            else if (Mathf.Abs(deltaZ) > 0.01f)
            {
                if (deltaZ >= 0f)
                {
                    SetCrossVer(true);
                    _animator.SetFloat("Speed", horizontalSpeed);
                }
                else
                {
                    SetCrossVer(false);
                    _animator.SetFloat("Speed", -horizontalSpeed);
                }
            }
        }
        else
        {
            _animator.SetFloat("Speed", 0f);
        }
    }

    // VA 0xE3A018
    private float GetCurrentSpeed(float deltaX, float deltaZ)
    {
        if (IsSitting)
        {
            return speedSitting;
        }
        if (deltaZ < 0f)
        {
            return speedBack;
        }
        if (!left && !right)
        {
            return speed * PerkHelper.GetSpeedСoeff();
        }
        return speedSide;
    }

    // VA 0xE3A074
    private void ClearCross()
    {
        right = false;
        left = false;
        up = false;
        down = false;
    }

    // VA 0xE3A07C
    private void SetCrossVer(bool _up)
    {
        up = _up;
        down = !_up;
    }

    // VA 0xE3A08C
    private void SetCrossHor(bool _right)
    {
        right = _right;
        _animator.SetBool("Right", _right);
        left = !_right;
        _animator.SetBool("Left", !_right);
    }

    // VA 0xE3A120 (Mathf.Clamp inlined)
    public void Rotate(Vector3 rotation, float minimumVert, float maximumVert)
    {
        if (!_charController.enabled)
        {
            return;
        }
        float rotationX = _camera.transform.eulerAngles.x - rotation.x;
        if (rotationX > 180f)
        {
            rotationX -= 360f;
        }
        rotationX = Mathf.Clamp(rotationX, minimumVert, maximumVert);
        _camera.transform.SetEulerAngles(rotationX, _camera.transform.eulerAngles.y, 0f);
        transform.SetEulerAngles(0f, rotation.y + transform.eulerAngles.y, 0f);
    }

    // VA 0xE3A254
    public void Rotate(Vector3 rotation)
    {
        _camera.transform.SetEulerAngles(rotation.x, _camera.transform.eulerAngles.y, 0f);
        transform.SetEulerAngles(0f, rotation.y + transform.eulerAngles.y, 0f);
    }

    // VA 0xE3A304
    public void SitDown()
    {
        IsSitting = true;
        _animator.SetBool("Sitting", true);
        StartCoroutine(ChangeSitDownCapsule());
    }

    // VA 0xE3A37C (iterator <ChangeSitDownCapsule>d__69, MoveNext VA 0xE3B2CC)
    private IEnumerator ChangeSitDownCapsule()
    {
        yield return new WaitForSeconds(0.25f);
        _charController.height = _sitHeight;
        _charController.center = _sitCenter;
        _charController.radius = _sitRadius;
    }

    // VA 0xE3A404
    public void StandUp()
    {
        if (CanStand())
        {
            IsSitting = false;
            _animator.SetBool("Sitting", false);
            StartCoroutine(ChangeStandUpCapsule());
        }
        else
        {
            MessageManager.Instance.ShowMessageWithDuration("Game/CantStand");
        }
    }

    // VA 0xE3A510
    private bool CanStand()
    {
        RaycastHit hit = default(RaycastHit);
        Physics.Raycast(_camera.transform.position, Vector3.up, out hit);
        Debug.DrawRay(_camera.transform.position, Vector3.up);
        return hit.distance == 0f || hit.distance >= _distanceToStand;
    }

    // VA 0xE3A6E8 (iterator <ChangeStandUpCapsule>d__71, MoveNext VA 0xE3B3F4)
    private IEnumerator ChangeStandUpCapsule()
    {
        _charController.height = _defautHeight;
        _charController.center = new Vector3(_defaultCenter.x, _defaultCenter.y, _sitCenter.z);
        yield return new WaitForSeconds(0.25f);
        _charController.radius = _defaultRadius;
        _charController.center = _defaultCenter;
    }

    // VA 0xE3A770 (EnemyManager.GetEnemy() inlined: _enemy)
    public void Hide()
    {
        if (_possibleShelter == null)
        {
            return;
        }
        Enemy enemy = GameManager.Instance.Enemy.GetEnemy();
        if (enemy != null && enemy.gameObject.activeSelf && enemy.LookingAtPlayer())
        {
            enemy.ShelterWithPlayer = _possibleShelter;
        }
        SetActive(false, false);
        _currentShelter = _possibleShelter;
        _currentShelter.SetActiveCamera(true);
        IsHidding = true;
    }

    // VA 0xE3A890
    public void Unhide()
    {
        Enemy enemy = GameManager.Instance.Enemy.GetEnemy();
        if (enemy != null)
        {
            enemy.ShelterWithPlayer = null;
        }
        SetActive(true, false);
        GameManager.Instance.Player.Rotate(_camera.transform.eulerAngles);
        transform.SetEulerAngles(0f, _currentShelter.camShelter.transform.eulerAngles.y, 0f);
        _camera.transform.SetEulerAngles(0f, _camera.transform.eulerAngles.y, 0f);
        _currentShelter.SetActiveCamera(false);
        _currentShelter = null;
        IsHidding = false;
    }

    // VA 0xE3AA24
    public void Die()
    {
        if (_currentShelter != null && _currentShelter.IsActiveCamera())
        {
            Unhide();
        }
        Respawn();
    }

    // VA 0xE3AAA8
    public void Respawn()
    {
        GameManager.Instance.Level.ActivateBedroom();
        GameManager.Instance.Player.Create(PlayerStartPoint.Respawn, LocationType.Park, true);
        GameManager.Instance.Music.Play("Park", false);
    }

    // VA 0xE3AB60
    public void SetPossibleShelter(Shelter shelter)
    {
        _possibleShelter = shelter;
    }

    // VA 0xE3AB68
    public void SetSavePoint(PlayerStartPoint? savePoint)
    {
        SavePoint = savePoint;
    }

    // VA 0xE3AB70 (closure <>c__DisplayClass79_0, lambda b__0 VA 0xE3B2A8: x => x.startPoint == startPoint)
    public void MoveToStartPoint(PlayerStartPoint startPoint)
    {
        PlayerLevelStart levelStart = FindObjectsOfType<PlayerLevelStart>().Single(x => x.startPoint == startPoint);
        if (levelStart.isSitting)
        {
            SitDown();
        }
        Teleport.Move(gameObject, levelStart.transform.position);
        transform.eulerAngles = levelStart.transform.eulerAngles;
    }

    // VA 0xE3AD2C
    public void MoveToObject(GameObject gameObject)
    {
        Vector3 destination = gameObject.transform.position;
        destination.y = transform.position.y;
        GameManager.Instance.Player.Move(destination);
        GameManager.Instance.Player.Rotate(gameObject.transform.eulerAngles);
    }

    // VA 0xE3AE20 (lambda <>c.<HaveFlashlight>b__81_0 VA 0xE3B254: x => x.name == "Flashlight")
    public bool HaveFlashlight()
    {
        return GameManager.Instance.Inventory.Items.Any(x => x.name == "Flashlight");
    }

    // VA 0xE3AF3C
    public void OnFlashlight()
    {
        FlashlightOn = true;
        _flashlight.enabled = true;
    }

    // VA 0xE3AF64
    public void OffFlashlight()
    {
        FlashlightOn = false;
        _flashlight.enabled = false;
    }

    // VA 0xE3AF88
    public void LockControl(bool isLock)
    {
        _charController.Move(Vector3.zero);
        _charController.enabled = !isLock;
    }

    // VA 0xE3B010
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body != null && !body.isKinematic)
        {
            body.linearVelocity = hit.moveDirection * pushForce;
        }
    }

    // VA 0xE3B0E4
    public void RotateOnClown(Enemy enemy, float speed)
    {
        StartCoroutine(RotateOnClownCoroutine(enemy, speed));
    }

    // VA 0xE3B104 (iterator <RotateOnClownCoroutine>d__87, MoveNext VA 0xE3B538). Quaternion.eulerAngles and
    // Quaternion.Euler are inlined (Internal_ToEulerRad * 57.29578 / Internal_FromEulerRad * 0.017453292).
    private IEnumerator RotateOnClownCoroutine(Enemy enemy, float speed)
    {
        EnemyLook enemyLook = enemy.GetComponentInChildren<EnemyLook>();
        float elapsed = 0f;
        Quaternion from = transform.rotation;
        Quaternion fromCam = _camera.transform.rotation;
        Vector3 direction = (enemy.Position - transform.position).normalized;
        Vector3 directionCam = (enemyLook.transform.position - _camera.transform.position).normalized;
        Quaternion to = Quaternion.LookRotation(direction);
        Quaternion toCam = Quaternion.Euler(Quaternion.LookRotation(directionCam).eulerAngles.x, to.eulerAngles.y, to.eulerAngles.z);
        while (speed > 0f && elapsed < speed)
        {
            transform.rotation = Quaternion.Slerp(from, to, elapsed / speed);
            _camera.transform.rotation = Quaternion.Slerp(fromCam, toCam, elapsed / speed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = to;
        _camera.transform.rotation = toCam;
    }
}
