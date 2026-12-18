// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/PlayerManager.txt. "VA" = virtual address in libil2cpp.so.
// Delegate targets of OnEnable/OnDisable read from the method references in the disassembly.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

[CreateAssetMenu(fileName = "PlayerManager", menuName = "Managers/Player manager")]
public class PlayerManager : ScriptableObject
{
    private Player _player;

    private bool _isQuitting;

    public GameObject playerPrefab;

    // VA 0xE6D914
    public Player Create(PlayerStartPoint startPoint, LocationType settingsType, bool isActive = true)
    {
        Remove();
        _player = Instantiate(playerPrefab).GetComponent<Player>();
        _player.SetSettings(PlayerSettings.GetSettings(settingsType));
        _player.MoveToStartPoint(startPoint);
        EventManager.Instance.SendEvent(EventsNames.UI.UPDATE_SITDOWN_BUTTON);
        EventManager.Instance.SendEvent(EventsNames.Game.UPDATE_POST_PROCESS);
        SetActive(isActive);
        if (startPoint == PlayerStartPoint.BuildingAfterFiveRooms)
        {
            GameManager.Instance.Hint.Done("FifthRoom");
        }
        return _player;
    }

    // VA 0xE6DB7C
    public void Remove()
    {
        if (_player != null)
        {
            SetActive(false);
            Destroy(_player.gameObject);
        }
    }

    // VA 0xE6DC30
    public void SetActive(bool isActive)
    {
        _player.SetActive(isActive, false);
    }

    // VA 0xE6DC50
    public Player GetPlayer()
    {
        return _player;
    }

    // VA 0xE6DC58
    public bool Exists()
    {
        return _player != null;
    }

    // VA 0xE6DCB8 ("_player" is tested with a raw null check)
    public Vector3 GetPosition()
    {
        if ((object)_player == null)
        {
            return Vector3.zero;
        }
        return _player.gameObject.transform.position;
    }

    // VA 0xE6DD2C
    public void SetActiveOnlyCamera(bool isActive)
    {
        _player.SetActive(isActive, true);
    }

    // VA 0xE6DD4C
    public void SetActiveShelter(bool isActive)
    {
        _player.SetActiveShelter(isActive);
    }

    // VA 0xE6DD68
    public void Move(Vector3 destination)
    {
        if (_player != null)
        {
            Teleport.Move(_player.gameObject, destination);
        }
    }

    // VA 0xE6DE24
    public void MoveToObject(GameObject gameObject)
    {
        if (_player != null)
        {
            _player.MoveToObject(gameObject);
        }
    }

    // VA 0xE6DEBC
    public void Rotate(Vector3 rotation)
    {
        if (_player != null)
        {
            _player.Rotate(rotation);
            _player.transform.SetEulerAngles(0f, rotation.y, 0f);
        }
    }

    // VA 0xE6DF94
    public void RotateOnClown(Enemy clown, float speed = 0f)
    {
        if (_player != null)
        {
            _player.RotateOnClown(clown, speed);
        }
    }

    // VA 0xE6E040 (name starts with the Cyrillic letter U+0421 as in the metadata)
    public bool СheckVisible(GameObject target)
    {
        if (_player != null && _player.IsActive && target != null)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
            return GeometryUtility.TestPlanesAABB(planes, target.GetComponent<Collider>().bounds);
        }
        return false;
    }

    // VA 0xE6E170 (raw null check)
    public PlayerStartPoint? GetSavePoint()
    {
        if ((object)_player != null)
        {
            return _player.SavePoint;
        }
        return null;
    }

    // VA 0xE6E188 (raw null check)
    public void RemoveWeapon()
    {
        if ((object)_player != null)
        {
            _player.RemoveWeapons();
        }
    }

    // VA 0xE6E19C
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE6E1A8
    private void OnEnable()
    {
        Debug.Log("PlayerManager подписка на события");
        EventManager.Instance.StartListening<PlayerMovementEventParam>(EventsNames.Player.MOVEMENT, OnPlayerMovement);
        EventManager.Instance.StartListening<PlayerRotationEventParam>(EventsNames.Player.ROTATION, OnPlayerRotation);
        EventManager.Instance.StartListening(EventsNames.Player.SIT_DOWN, OnPlayerSitDown);
        EventManager.Instance.StartListening(EventsNames.Player.TRY_STAND_UP, OnPlayerStandUp);
        EventManager.Instance.StartListening(EventsNames.Player.HIDING, OnPlayerHiding);
        EventManager.Instance.StartListening(EventsNames.Player.UNHIDING, OnPlayerUnhiding);
        EventManager.Instance.StartListening(EventsNames.Player.DIES, OnPlayerDies);
        EventManager.Instance.StartListening(EventsNames.Player.RESPAWN, OnPlayerRespawn);
        EventManager.Instance.StartListening<Shelter>(EventsNames.Game.POSSIBLE_SHELTER, SetPossibleShelter);
        EventManager.Instance.StartListening(EventsNames.Player.FLASHLIGHT_ON, OnFlashlight);
        EventManager.Instance.StartListening(EventsNames.Player.FLASHLIGHT_OFF, OffFlashlight);
        EventManager.Instance.StartListening<bool>(EventsNames.Player.LOCK_CONTROL, OnLockControl);
        EventManager.Instance.StartListening<PlayerStartPoint?>(EventsNames.Game.SAVE_POINT, SetSavePoint);
        EventManager.Instance.StartListening<WeaponType>(EventsNames.Player.SET_WEAPON, OnSetWeapon);
        EventManager.Instance.StartListening(EventsNames.Player.ATTACK, OnPlayerAttack);
        EventManager.Instance.StartListening<bool>(EventsNames.UI.VISIBLE_ATTACK_BUTTON, OnVisibleWeapon);
    }

    // VA 0xE6ECCC
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        Debug.Log("PlayerManager отписка от событий");
        EventManager.Instance.StopListening<PlayerMovementEventParam>(EventsNames.Player.MOVEMENT, OnPlayerMovement);
        EventManager.Instance.StopListening<PlayerRotationEventParam>(EventsNames.Player.ROTATION, OnPlayerRotation);
        EventManager.Instance.StopListening(EventsNames.Player.SIT_DOWN, OnPlayerSitDown);
        EventManager.Instance.StopListening(EventsNames.Player.TRY_STAND_UP, OnPlayerStandUp);
        EventManager.Instance.StopListening(EventsNames.Player.HIDING, OnPlayerHiding);
        EventManager.Instance.StopListening(EventsNames.Player.UNHIDING, OnPlayerUnhiding);
        EventManager.Instance.StopListening(EventsNames.Player.DIES, OnPlayerDies);
        EventManager.Instance.StopListening(EventsNames.Player.RESPAWN, OnPlayerRespawn);
        EventManager.Instance.StopListening<Shelter>(EventsNames.Game.POSSIBLE_SHELTER, SetPossibleShelter);
        EventManager.Instance.StopListening(EventsNames.Player.FLASHLIGHT_ON, OnFlashlight);
        EventManager.Instance.StopListening(EventsNames.Player.FLASHLIGHT_OFF, OffFlashlight);
        EventManager.Instance.StopListening<bool>(EventsNames.Player.LOCK_CONTROL, OnLockControl);
        EventManager.Instance.StopListening<PlayerStartPoint?>(EventsNames.Game.SAVE_POINT, SetSavePoint);
        EventManager.Instance.StopListening<WeaponType>(EventsNames.Player.SET_WEAPON, OnSetWeapon);
        EventManager.Instance.StopListening(EventsNames.Player.ATTACK, OnPlayerAttack);
        EventManager.Instance.StopListening<bool>(EventsNames.UI.VISIBLE_ATTACK_BUTTON, OnVisibleWeapon);
    }

    // VA 0xE6F814
    private void OnPlayerMovement(PlayerMovementEventParam eventParam)
    {
        if (_player != null)
        {
            _player.Move(eventParam.deltaX, eventParam.deltaZ);
        }
    }

    // VA 0xE6F8B0
    private void OnPlayerRotation(PlayerRotationEventParam eventParam)
    {
        if (_player != null)
        {
            _player.Rotate(eventParam.rotation, eventParam.minimumVert, eventParam.maximumVert);
        }
    }

    // VA 0xE6F954 (raw null check)
    private void OnPlayerSitDown()
    {
        if ((object)_player != null)
        {
            _player.SitDown();
        }
    }

    // VA 0xE6F968
    private void OnPlayerStandUp()
    {
        if (_player == null)
        {
            return;
        }
        _player.StandUp();
        if (!_player.IsSitting)
        {
            EventManager.Instance.SendEvent(EventsNames.Player.STAND_UP);
        }
    }

    // VA 0xE6FAA8 (raw null check)
    private void OnPlayerHiding()
    {
        if ((object)_player != null)
        {
            _player.Hide();
        }
    }

    // VA 0xE6FABC (raw null check)
    private void OnPlayerUnhiding()
    {
        if ((object)_player != null)
        {
            _player.Unhide();
        }
    }

    // VA 0xE6FAD0. LevelManager field at 0x58 is "_currentLevel" (LevelBase), whose field at 0x10 is the boxed value.
    private void OnPlayerDies()
    {
        if (_player == null)
        {
            return;
        }
        if (ProgressManager.Instance.PlayerInfo.Lives == 1)
        {
            if (!ProgressManager.Instance.PlayerInfo.UsedExtraLife)
            {
                EventManager.Instance.SendEvent(EventsNames.UI.EXTRA_LIFE, true);
                return;
            }
            GeneralProgressManager.Instance.AddOpenedEnding(LevelInfo.EndBad);
            EventManager.Instance.SendEvent(EventsNames.Game.START_FINAL_SCENE);
            GameManager.Instance.Level.StartFinalScene();
            Remove();
            return;
        }
        // UNCERTAIN: the dictionary value is a boxed 4-byte field read at offset 0x10 of LevelManager.CurrentLevel
        // (LevelBase.Level, a LevelInfo); the boxing TypeInfo slot is scrambled.
        Analytics.CustomEvent("PlayerDied", new Dictionary<string, object> { { "level", GameManager.Instance.Level.CurrentLevel.Level } });
        _player.Die();
        ProgressManager.Instance.PlayerInfo.Lives--;
        EventManager.Instance.SendEvent(EventsNames.Game.WAKE_UP_AFTER_DEAD);
        if (ProgressManager.Instance.PlayerInfo.Lives == 1)
        {
            GameManager.Instance.Level.LoadFinalSceneAsync(LevelInfo.EndBad);
        }
    }

    // VA 0xE70098
    private void OnPlayerRespawn()
    {
        _player.Respawn();
    }

    // VA 0xE700B0 (Player.SetPossibleShelter inlined; raw null check)
    private void SetPossibleShelter(Shelter shelter)
    {
        if ((object)_player != null)
        {
            _player.SetPossibleShelter(shelter);
        }
    }

    // VA 0xE700C0 (raw null check)
    private void OnFlashlight()
    {
        if ((object)_player != null)
        {
            _player.OnFlashlight();
        }
    }

    // VA 0xE700D4 (raw null check)
    private void OffFlashlight()
    {
        if ((object)_player != null)
        {
            _player.OffFlashlight();
        }
    }

    // VA 0xE700E8 (raw null check)
    private void OnLockControl(bool isLock)
    {
        if ((object)_player != null)
        {
            _player.LockControl(isLock);
        }
    }

    // VA 0xE70100 (raw null check)
    private void SetSavePoint(PlayerStartPoint? savePoint)
    {
        if ((object)_player != null)
        {
            _player.SetSavePoint(savePoint);
        }
    }

    // VA 0xE70114 (interface call IWeapon.Fire, slot 1)
    private void OnPlayerAttack()
    {
        _player.Weapon.Fire();
    }

    // VA 0xE701C0
    private void OnSetWeapon(WeaponType type)
    {
        _player.SetWeapon(type);
    }

    // VA 0xE701D8
    private void OnVisibleWeapon(bool isVisible)
    {
        if (!isVisible)
        {
            _player.RemoveWeapons();
        }
    }
}
